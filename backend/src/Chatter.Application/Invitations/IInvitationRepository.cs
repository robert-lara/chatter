using Chatter.Domain.Users;

namespace Chatter.Application.Invitations;

public interface IInvitationRepository
{
    Task AddAsync(Invitation invitation, CancellationToken cancellationToken);

    Task<Invitation> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);

    Task SaveAsync(Invitation invitation, CancellationToken cancellationToken);
}
