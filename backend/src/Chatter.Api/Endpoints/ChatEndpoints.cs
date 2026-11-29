using Chatter.Api.Contracts;
using Chatter.Api.Security;
using Chatter.Application.Abstractions;
using Chatter.Application.Chats;

namespace Chatter.Api.Endpoints;

public static class ChatEndpoints
{
    private const string ChatsRoute = "/api/chats";
    private const string ChatByIdRoute = "/api/chats/{chatId:guid}";
    private const string HistoryRoute = "/api/chats/{chatId:guid}/history";
    private const string MessagesRoute = "/api/chats/{chatId:guid}/messages";

    public static IEndpointRouteBuilder MapChatEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet(ChatsRoute, ListChatsAsync).WithName(nameof(ListChatsAsync));
        routes.MapGet(ChatByIdRoute, GetChatByIdAsync).WithName(nameof(GetChatByIdAsync));
        routes.MapPut(ChatByIdRoute, RenameChatAsync).WithName(nameof(RenameChatAsync));
        routes.MapDelete(ChatByIdRoute, DeleteChatAsync).WithName(nameof(DeleteChatAsync));
        routes.MapPut(HistoryRoute, ChangeHistoryAsync).WithName(nameof(ChangeHistoryAsync));
        routes.MapPost(ChatsRoute, CreateChatAsync).WithName(nameof(CreateChatAsync));
        routes.MapPost(MessagesRoute, SendMessageAsync).WithName(nameof(SendMessageAsync))
            .RequireRateLimiting(RateLimitPolicies.Messages);
        return routes;
    }

    private static async Task<IResult> SendMessageAsync(
        Guid chatId,
        SendMessageRequest request,
        ICommandHandler<SendMessageCommand, SendMessageResult> handler,
        CancellationToken cancellationToken)
    {
        var command = new SendMessageCommand(chatId, request.Content ?? string.Empty);
        var result = await handler.HandleAsync(command, cancellationToken);
        return Results.Ok(new SendMessageResponse(ToResponse(result.UserMessage), ToResponse(result.ReplyMessage)));
    }

    private static MessageResponse ToResponse(MessageDto message)
    {
        return new MessageResponse(message.Id, message.Role.ToString(), message.Content, message.CreatedAtUtc);
    }

    private static async Task<IResult> ListChatsAsync(
        IQueryHandler<ListChatsQuery, IReadOnlyList<ChatSummaryDto>> handler,
        CancellationToken cancellationToken)
    {
        var chats = await handler.HandleAsync(new ListChatsQuery(), cancellationToken);
        var response = chats.Select(chat => new ChatSummaryResponse(chat.Id, chat.Title, chat.CreatedAtUtc));
        return Results.Ok(response);
    }

    private static async Task<IResult> GetChatByIdAsync(
        Guid chatId,
        IQueryHandler<GetChatByIdQuery, ChatDetailDto> handler,
        CancellationToken cancellationToken)
    {
        var chat = await handler.HandleAsync(new GetChatByIdQuery(chatId), cancellationToken);
        var messages = chat.Messages
            .Select(message => new MessageResponse(
                message.Id,
                message.Role.ToString(),
                message.Content,
                message.CreatedAtUtc))
            .ToList();
        return Results.Ok(new ChatDetailResponse(chat.Id, chat.Title, chat.CreatedAtUtc, chat.UseHistory, messages));
    }

    private static async Task<IResult> CreateChatAsync(
        CreateChatRequest request,
        ICommandHandler<CreateChatCommand, Guid> handler,
        CancellationToken cancellationToken)
    {
        var chatId = await handler.HandleAsync(new CreateChatCommand(request.Title ?? string.Empty), cancellationToken);
        return Results.Created($"{ChatsRoute}/{chatId}", new CreateChatResponse(chatId));
    }

    private static async Task<IResult> ChangeHistoryAsync(
        Guid chatId,
        ChangeChatHistoryRequest request,
        ICommandHandler<ChangeChatHistoryCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new ChangeChatHistoryCommand(chatId, request.UseHistory), cancellationToken);
        return Results.NoContent();
    }

    private static async Task<IResult> RenameChatAsync(
        Guid chatId,
        RenameChatRequest request,
        ICommandHandler<RenameChatCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new RenameChatCommand(chatId, request.Title ?? string.Empty), cancellationToken);
        return Results.NoContent();
    }

    private static async Task<IResult> DeleteChatAsync(
        Guid chatId,
        ICommandHandler<DeleteChatCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new DeleteChatCommand(chatId), cancellationToken);
        return Results.NoContent();
    }
}
