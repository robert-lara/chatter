namespace Chatter.Application.Health;

public sealed record ReadinessDto(bool IsReady, string Status);
