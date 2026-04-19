using Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence.Data;

// Initierar databasen vid uppstart och kör migrationer om databasen behöver uppdateras.
internal static class PersistenceInitializer
{
    public static async Task InitializeDatabaseAsync(IServiceProvider serviceProvider)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersistenceContext>();

        if (context.Database.IsSqlite())
        {
            await context.Database.EnsureCreatedAsync();
        }
        else
        {
            // Kör migrationer automatiskt för relationsdatabasen så att databasen uppdateras vid uppstart.
            await context.Database.MigrateAsync();
        }
    }
}
