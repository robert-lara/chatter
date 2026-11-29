namespace Chatter.Application.Flows;

public sealed class UnknownConditionAnswerException : Exception
{
    public UnknownConditionAnswerException(string answer)
        : base($"The evaluator chose \"{answer}\", which is not one of the answers of the condition.")
    {
    }
}
