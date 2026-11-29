namespace Chatter.Api.Contracts;

public sealed record LoginResponse(bool RequiresTwoFactor, UserResponse? User);
