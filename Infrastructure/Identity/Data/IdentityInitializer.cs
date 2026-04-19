using Infrastructure.Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Identity.Data;

internal class IdentityInitializer
{
    // Skapar de standardroller som systemet behöver, till exempel Admin och Member, om de inte redan finns i databasen.
    public static async Task InitializeDefultRolesAsync(IServiceProvider serviceProvider)
    {
        // Skapar ett nytt scope från den inkommande service providern.
        await using var scope = serviceProvider.CreateAsyncScope();

        // Hämtar RoleManager från tjänstcontainern i det skapade scopet.
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        //Skapar en lista med objekt av typen IdentityRole
        var roles = new List<IdentityRole>()
        {
            new("Admin"),
            new("Member")
        };

        // Går igenom varje roll i listan och skapar den om den inte redan finns.
        foreach (var role in roles)
            if (!await roleManager.RoleExistsAsync(role.Name!))
                await roleManager.CreateAsync(role);
    }


    // Skapar ett förvalt adminkonto och lägger det i rollen Admin om inga användare finns i databasen.
    public static async Task InitializeDefaultAdminAccountsAsync(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        var admins = new List<AppUser>
        {
            AppUser.Create("admin@domain.local", true)
        };

        //Admin skapas bara om inga användare finns
        if (!await userManager.Users.AnyAsync())
        {
            var password = configuration.GetValue<string>("DefaultAdmin:Password");
            var roleName = "Admin";

            foreach (var user in admins)
            {
                var created = await userManager.CreateAsync(user, password);
                if (created.Succeeded)
                {
                    if (await roleManager.RoleExistsAsync(roleName))
                        await userManager.AddToRoleAsync(user, roleName);
                }
            }
        }
    }
}
