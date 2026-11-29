namespace Chatter.Domain.Flows;

public sealed class FlowNode
{
    public const int MaximumPromptLength = 4000;

    private static readonly IReadOnlyList<string> NoAnswers = [];

    private FlowNode()
    {
        PromptText = string.Empty;
        Answers = NoAnswers;
    }

    private FlowNode(
        Guid id,
        NodeKind kind,
        string promptText,
        double x,
        double y,
        IReadOnlyList<string> answers,
        EvaluatorKind evaluator)
    {
        Id = id;
        Kind = kind;
        PromptText = promptText;
        X = x;
        Y = y;
        Answers = answers;
        Evaluator = evaluator;
    }

    public Guid Id { get; private set; }

    public NodeKind Kind { get; private set; }

    public string PromptText { get; private set; }

    public double X { get; private set; }

    public double Y { get; private set; }

    public IReadOnlyList<string> Answers { get; private set; }

    public EvaluatorKind Evaluator { get; private set; }

    public static FlowNode CreateInput()
    {
        return Create(Guid.NewGuid(), NodeKind.Input, string.Empty, 0, 0);
    }

    public static FlowNode CreateOutput()
    {
        return Create(Guid.NewGuid(), NodeKind.Output, string.Empty, 0, 0);
    }

    public static FlowNode CreateAddPrompt(string promptText)
    {
        return Create(Guid.NewGuid(), NodeKind.AddPrompt, promptText, 0, 0);
    }

    public static FlowNode CreateRunPrompt(string promptText)
    {
        return Create(Guid.NewGuid(), NodeKind.RunPrompt, promptText, 0, 0);
    }

    public static FlowNode CreateCondition(string question, IReadOnlyList<string> answers)
    {
        return Create(Guid.NewGuid(), NodeKind.Condition, question, 0, 0, answers);
    }

    public static FlowNode Create(
        Guid id,
        NodeKind kind,
        string promptText,
        double x,
        double y,
        IReadOnlyList<string>? answers = null,
        EvaluatorKind evaluator = EvaluatorKind.Anthropic)
    {
        var text = NeedsPromptText(kind) ? RequirePromptText(promptText) : string.Empty;
        var kept = kind == NodeKind.Condition
            ? (answers ?? NoAnswers).Select(answer => answer.Trim()).ToList()
            : NoAnswers;

        return new FlowNode(id, kind, text, x, y, kept, evaluator);
    }

    private static bool NeedsPromptText(NodeKind kind)
    {
        return kind is NodeKind.AddPrompt or NodeKind.RunPrompt or NodeKind.Condition;
    }

    private static string RequirePromptText(string promptText)
    {
        if (string.IsNullOrWhiteSpace(promptText))
        {
            throw new EmptyPromptTextException();
        }

        var trimmed = promptText.Trim();

        return trimmed.Length <= MaximumPromptLength ? trimmed : throw new PromptTextTooLongException();
    }
}
