using Chatter.Application.Users;
using Chatter.Domain.Users;
using System.Linq.Expressions;
using Chatter.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Chatter.Infrastructure.Identity;

public sealed class IdentityUserReader : IUserReader
{
    private readonly ChatterDbContext _dbContext;

    public IdentityUserReader(ChatterDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<UserDto>> ListAsync(CancellationToken cancellationToken)
    {
        var rows = await QueryRows(user => true).ToListAsync(cancellationToken);
        return rows.OrderBy(row => row.Email).Select(ToDto).ToList();
    }

    public async Task<UserDto> ReadAsync(Guid userId, CancellationToken cancellationToken)
    {
        var row = await QueryRows(user => user.Id == userId).SingleOrDefaultAsync(cancellationToken);
        return row is null ? throw new UserNotFoundException() : ToDto(row);
    }

    private IQueryable<UserRow> QueryRows(Expression<Func<ApplicationUser, bool>> filter)
    {
        return from user in _dbContext.Users.AsNoTracking().Where(filter)
            join userRole in _dbContext.UserRoles on user.Id equals userRole.UserId
            join role in _dbContext.Roles on userRole.RoleId equals role.Id
            select new UserRow(user.Id, user.Email!, role.Name!, user.IsActive, user.TwoFactorEnabled, user.CreatedAtUtc);
    }

    private static UserDto ToDto(UserRow row)
    {
        var role = Enum.Parse<UserRole>(row.RoleName);
        return new UserDto(
            row.Id,
            row.Email,
            role,
            row.IsActive,
            row.IsTwoFactorEnabled,
            DateTime.SpecifyKind(row.CreatedAtUtc, DateTimeKind.Utc));
    }

    private sealed record UserRow(
        Guid Id,
        string Email,
        string RoleName,
        bool IsActive,
        bool IsTwoFactorEnabled,
        DateTime CreatedAtUtc);
}
