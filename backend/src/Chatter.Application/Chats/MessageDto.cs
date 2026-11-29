using Chatter.Domain.Chats;

namespace Chatter.Application.Chats;

public sealed record MessageDto(Guid Id, MessageRole Role, string Content, DateTime CreatedAtUtc);
