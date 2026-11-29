using Chatter.Domain.Chats;
using Chatter.Domain.Flows;
using Chatter.Infrastructure.Persistence;
using Chatter.Tests.Database;
using Microsoft.EntityFrameworkCore;

namespace Chatter.Tests.Flows;

public sealed class FlowRepositoryTests : IDisposable
{
    private readonly TestDatabase _database = new();
    private readonly DbContextOptions<ChatterDbContext> _options;

    public FlowRepositoryTests()
    {
        _options = new DbContextOptionsBuilder<ChatterDbContext>().UseSqlServer(_database.ConnectionString).Options;
        using var dbContext = new ChatterDbContext(_options);
        dbContext.Database.Migrate();
    }

    public void Dispose()
    {
        _database.Dispose();
    }

    [Fact]
    public async Task GetByChatIdAsync_ChatWithoutStoredFlow_ReturnsDefaultFlow()
    {
        using var dbContext = new ChatterDbContext(_options);
        var repository = new FlowRepository(dbContext);

        var flow = await repository.GetByChatIdAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Equal(2, flow.Nodes.Count);
    }

    [Fact]
    public async Task SaveAsync_FlowWithPrompts_CanBeReadBackInChainOrder()
    {
        var chat = Chat.Create("Planning", Guid.NewGuid(), DateTime.UtcNow);
        var input = FlowNode.CreateInput();
        var addPrompt = FlowNode.CreateAddPrompt("Translate:");
        var runPrompt = FlowNode.CreateRunPrompt("Answer");
        var output = FlowNode.CreateOutput();
        var flow = Flow.Create(
            chat.Id,
            [input, addPrompt, runPrompt, output],
            [FlowEdge.Connect(input, addPrompt), FlowEdge.Connect(addPrompt, runPrompt), FlowEdge.Connect(runPrompt, output)]);

        using (var writeContext = new ChatterDbContext(_options))
        {
            writeContext.Chats.Add(chat);
            await writeContext.SaveChangesAsync();
            await new FlowRepository(writeContext).SaveAsync(flow, CancellationToken.None);
        }

        using var readContext = new ChatterDbContext(_options);
        var loaded = await new FlowRepository(readContext).GetByChatIdAsync(chat.Id, CancellationToken.None);

        var loadedNodes = loaded.InExecutionOrder();
        Assert.Equal(flow.Id, loaded.Id);
        Assert.Equal(
            new[] { NodeKind.Input, NodeKind.AddPrompt, NodeKind.RunPrompt, NodeKind.Output },
            loadedNodes.Select(node => node.Kind));
        Assert.Equal("Translate:", loadedNodes[1].PromptText);
    }

    [Fact]
    public async Task SaveAsync_FlowWithCondition_KeepsAnswersAndConnectionLabels()
    {
        var chat = Chat.Create("Planning", Guid.NewGuid(), DateTime.UtcNow);
        var input = FlowNode.CreateInput();
        var condition = FlowNode.Create(
            Guid.NewGuid(),
            NodeKind.Condition,
            "Mood?",
            0,
            0,
            ["happy", "sad"],
            EvaluatorKind.Jev);
        var output = FlowNode.CreateOutput();
        var flow = Flow.Create(
            chat.Id,
            [input, condition, output],
            [
                FlowEdge.Connect(input, condition),
                FlowEdge.Connect(condition, "happy", output),
                FlowEdge.Connect(condition, "sad", output),
            ]);

        using (var writeContext = new ChatterDbContext(_options))
        {
            writeContext.Chats.Add(chat);
            await writeContext.SaveChangesAsync();
            await new FlowRepository(writeContext).SaveAsync(flow, CancellationToken.None);
        }

        using var readContext = new ChatterDbContext(_options);
        var loaded = await new FlowRepository(readContext).GetByChatIdAsync(chat.Id, CancellationToken.None);
        var loadedCondition = loaded.Nodes.Single(node => node.Kind == NodeKind.Condition);
        Assert.Equal(new[] { "happy", "sad" }, loadedCondition.Answers);
        Assert.Equal(EvaluatorKind.Jev, loadedCondition.Evaluator);
        Assert.Equal(new[] { "happy", "sad" }, loaded.Edges.Where(edge => edge.Answer is not null).Select(edge => edge.Answer!).Order());
    }

    [Fact]
    public async Task ReplaceAsync_ExistingFlow_SwapsItForTheNewOneKeepingNodeIds()
    {
        var chat = Chat.Create("Planning", Guid.NewGuid(), DateTime.UtcNow);
        var original = Flow.CreateDefault(chat.Id);
        using (var writeContext = new ChatterDbContext(_options))
        {
            writeContext.Chats.Add(chat);
            await writeContext.SaveChangesAsync();
            await new FlowRepository(writeContext).SaveAsync(original, CancellationToken.None);
        }

        var input = original.InExecutionOrder()[0];
        var output = original.InExecutionOrder()[1];
        var prompt = FlowNode.Create(Guid.NewGuid(), NodeKind.AddPrompt, "Be brief", 7, 8);
        var replacement = Flow.Create(
            chat.Id,
            [input, prompt, output],
            [FlowEdge.Connect(input, prompt), FlowEdge.Connect(prompt, output)]);

        using (var replaceContext = new ChatterDbContext(_options))
        {
            await new FlowRepository(replaceContext).ReplaceAsync(replacement, 0, CancellationToken.None);
        }

        using var readContext = new ChatterDbContext(_options);
        var loaded = await new FlowRepository(readContext).GetByChatIdAsync(chat.Id, CancellationToken.None);
        Assert.Equal(replacement.Id, loaded.Id);
        Assert.Equal(new[] { input.Id, prompt.Id, output.Id }, loaded.InExecutionOrder().Select(node => node.Id));
        Assert.Equal(7, loaded.InExecutionOrder()[1].X);
    }

    [Fact]
    public async Task ReplaceAsync_StaleRevision_ThrowsFlowChangedExceptionAndKeepsTheStoredFlow()
    {
        var chat = Chat.Create("Planning", Guid.NewGuid(), DateTime.UtcNow);
        var input = FlowNode.CreateInput();
        var output = FlowNode.CreateOutput();
        using (var setupContext = new ChatterDbContext(_options))
        {
            await new ChatRepository(setupContext).AddAsync(chat, CancellationToken.None);
            await new FlowRepository(setupContext).SaveAsync(
                Flow.Create(chat.Id, [input, output], [FlowEdge.Connect(input, output)]),
                CancellationToken.None);
        }

        using (var staleContext = new ChatterDbContext(_options))
        {
            var replacement = Flow.Create(chat.Id, [input, output], [FlowEdge.Connect(input, output)], revision: 6);

            await Assert.ThrowsAsync<Chatter.Application.Flows.FlowChangedException>(
                () => new FlowRepository(staleContext).ReplaceAsync(replacement, 5, CancellationToken.None));
        }

        using var readContext = new ChatterDbContext(_options);
        Assert.Equal(1, (await new FlowRepository(readContext).GetByChatIdAsync(chat.Id, CancellationToken.None)).Revision);
    }
}
