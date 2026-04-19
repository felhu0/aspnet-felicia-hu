using Application.Abstractions.Services.Identity;
using Infrastructure.Identity.Models;
using Infrastructure.Identity.Options;
using Infrastructure.Identity.Services;
using Infrastructure.Persistence.Contexts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;

namespace Infrastructure.Identity.Extensions;

public static class IdentityServiceCollectionExtensions
{
    public static IServiceCollection AddIdentity(this IServiceCollection services, IConfiguration configuration)
    {
        // Registrerar och konfigurerar Identity så att applikationen använder AppUser för användare och IdentityRole för roller, tillämpar regler för inloggning, unika e-postadresser och lösenord, kopplar Identity till databasen via PersistenceContext för att spara och hämta användardata, och aktiverar standardtokens som används för funktioner som lösenordsåterställning och kontoverifiering.
        services.AddIdentity<AppUser, IdentityRole>(x =>
        {
            x.SignIn.RequireConfirmedAccount = false;
            x.User.RequireUniqueEmail = true;
            x.Password.RequiredLength = 8;
        })
        .AddEntityFrameworkStores<PersistenceContext>()
        .AddDefaultTokenProviders();


        // Konfigurerar autentiseringscookien och anger vilka sidor som ska användas när [Authorize] upptäcker att användaren inte får komma in.
        services.ConfigureApplicationCookie(x =>
        {
            // LoginPath används för ej inloggade användare och AccessDeniedPath för inloggade användare som saknar behörighet.
            x.LoginPath = "/sign-in";
            x.LogoutPath = "/";
            x.AccessDeniedPath = "/denied";

            // Anger att cookien är nödvändig för appens funktion och hur länge inloggningen ska gälla, med förlängd giltighet vid fortsatt aktivitet.
            x.Cookie.IsEssential = true;
            x.ExpireTimeSpan = TimeSpan.FromDays(30);
            x.SlidingExpiration = true;
        });

        var authenticationBuilder = services.AddAuthentication();

        var githubOptions = configuration
            .GetSection(GitHubAuthenticationOptions.SectionName)
            .Get<GitHubAuthenticationOptions>();

        if (githubOptions is not null && !string.IsNullOrWhiteSpace(githubOptions.ClientId) && !string.IsNullOrWhiteSpace(githubOptions.ClientSecret))
        {
            authenticationBuilder.AddGitHub("GitHub", options =>
            {
                options.ClientId = githubOptions.ClientId;
                options.ClientSecret = githubOptions.ClientSecret;
                options.SignInScheme = IdentityConstants.ExternalScheme;
                options.CallbackPath = "/signin-github";

                options.Scope.Add("user:email");

                options.ClaimActions.MapJsonKey(ClaimTypes.NameIdentifier, "id");
                options.ClaimActions.MapJsonKey(ClaimTypes.Name, "name");
                options.ClaimActions.MapJsonKey("urn:github:picture", "avatar_url");
                options.ClaimActions.MapJsonKey("urn:github:url", "html_url");
                options.ClaimActions.MapJsonKey("urn:github:login", "login");

                options.SaveTokens = true;
            });
        }

        services.AddScoped<IAuthService, IdentityAuthService>();
        services.AddScoped<IUserService, IdentityUserService>();

        return services;
    }
}
