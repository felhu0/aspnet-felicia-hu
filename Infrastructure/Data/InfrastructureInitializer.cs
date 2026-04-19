using Infrastructure.Identity.Data;
using Infrastructure.Persistence.Data;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Data;

// Samlar all initieringslogik för Infrastructure på ett ställe,
// så att Program.cs blir renare och uppstarten enklare att underhålla.
public static class InfrastructureInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        // Ser till att databasen är redo att användas.
        await PersistenceInitializer.InitializeDatabaseAsync(serviceProvider);

        // Lägger till de roller som systemet behöver, till exempel Admin och Member.
        await IdentityInitializer.InitializeDefultRolesAsync(serviceProvider);

        // Skapar förvalda användarkonton, till exempel ett adminkonto.
        await IdentityInitializer.InitializeDefaultAdminAccountsAsync(serviceProvider, configuration);
    }
}
