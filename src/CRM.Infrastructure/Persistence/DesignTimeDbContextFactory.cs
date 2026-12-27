using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CRM.Infrastructure.Persistence;


public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<CrmDbContext>
{
    public CrmDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                               ?? "Server=localhost;Database=CrmDb;Trusted_Connection=True;TrustServerCertificate=True";
        return new CrmDbContext(new DbContextOptionsBuilder<CrmDbContext>().UseSqlServer(connectionString).Options);
    }
}
