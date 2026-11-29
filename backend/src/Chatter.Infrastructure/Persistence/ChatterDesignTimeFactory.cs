using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Chatter.Infrastructure.Persistence;

public sealed class ChatterDesignTimeFactory : IDesignTimeDbContextFactory<ChatterDbContext>
{
    private const string DesignTimeConnectionString = "Server=localhost;Database=ChatterDesignTime;Trusted_Connection=True;TrustServerCertificate=True";

    public ChatterDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ChatterDbContext>().UseSqlServer(DesignTimeConnectionString).Options;
        return new ChatterDbContext(options);
    }
}
