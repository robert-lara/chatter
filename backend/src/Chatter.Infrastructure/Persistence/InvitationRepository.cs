using Chatter.Application.Invitations;
using Chatter.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Chatter.Infrastructure.Persistence;

public sealed class InvitationRepository : IInvitationRepository
{
    private readonly ChatterDbContext _dbContext;

    public InvitationRepository(ChatterDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Invitation invitation, CancellationToken cancellationToken)
    {
        _dbContext.Invitations.Add(invitation);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<Invitation> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken)
    {
        var invitation = await _dbContext.Invitations
            .FirstOrDefaultAsync(stored => stored.TokenHash == tokenHash, cancellationToken);

        return invitation ?? throw new InvitationNotUsableException();
    }

    public async Task SaveAsync(Invitation invitation, CancellationToken cancellationToken)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
