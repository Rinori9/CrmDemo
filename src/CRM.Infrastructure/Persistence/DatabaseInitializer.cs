using CRM.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CRM.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, bool allowDemoData)
    {
        await using var scope = services.CreateAsyncScope();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        if (!configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup")) return;

        var db = scope.ServiceProvider.GetRequiredService<CrmDbContext>();
        if (!db.Database.GetMigrations().Any())
            throw new InvalidOperationException(
                "No EF Core migrations found. Run: dotnet ef migrations add InitialCreate " +
                "--project src/CRM.Infrastructure --startup-project src/CRM.API --output-dir Persistence/Migrations");
        await db.Database.MigrateAsync();

        if (allowDemoData && configuration.GetValue<bool>("Seed:Enabled"))
            await DbSeeder.SeedAsync(db, scope.ServiceProvider.GetRequiredService<IPasswordHasher>(),
                configuration["Seed:DemoPassword"], scope.ServiceProvider.GetRequiredService<TimeProvider>());
    }
}
