using Infrastructure.Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Presentation.WebApp.Areas.Authentication.Models;
using System.Security.Claims;

namespace Presentation.WebApp.Areas.Authentication.Controllers;


// Använder ASP.NET Core Identity för att hantera både vanlig inloggning med e-post/lösenord och extern inloggning via GitHub.
[Area("Authentication")]
[Route("sign-in")]
public class SignInController(SignInManager<AppUser> signInManager, UserManager<AppUser> userManager) : Controller
{
    [HttpGet("")]
    public IActionResult Index()
    {
        var redirect = RedirectWhenSignedIn;
        if (redirect is not null)
            return (redirect);

        return View();
    }

    [HttpPost("")]
    public async Task<IActionResult> Index(SignInForm form)
    {
        // Kontrollerar om formulärets data uppfyller modellens valideringsregler, till exempel att obligatoriska fält är korrekt ifyllda.
        if (!ModelState.IsValid)
        {
            ModelState.AddModelError(nameof(form.ErrorMessage), "Incorrect email address or password");
            return View(form);
        }

        // Resultatet kommer nu direkt från Identity via SignInManager i stället för från en egen authService.
        var result = await signInManager.PasswordSignInAsync(form.Email, form.Password, form.RememberMe, false);

        // Kontrollerar om Identity-inloggningen misslyckades.
        if (!result.Succeeded)
        {
            ModelState.AddModelError(nameof(form.ErrorMessage), "Incorrect email address or password");
            return View(form);
        }

        var redirect = RedirectWhenSignedIn;
        if (redirect is not null)
            return (redirect);

        return Redirect("/");
    }

    private IActionResult? RedirectWhenSignedIn
    {
        get
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Admin"))
                    return Redirect("/admin");

                if (User.IsInRole("Member"))
                    return Redirect("/me");

                return Redirect("/");
            }

            return null;
        }
    }

    [HttpPost("external-login")]
    [ValidateAntiForgeryToken]
    public IActionResult ExternalLogin(string provider, string? returnUrl = null)
    {
        // Skapar adressen som användaren ska skickas tillbaka till efter att den externa inloggningen hos GitHub har slutförts.
        var callbackUrl = Url.Action(nameof(ExternalLoginCallback), "SignIn", new { area = "Authentication", returnUrl });

        // Skapar inställningar för extern inloggning med vald leverantör.
        var properties = signInManager.ConfigureExternalAuthenticationProperties(provider, callbackUrl);

        // Startar den externa inloggningen och skickar användaren vidare till leverantören.
        return Challenge(properties, provider);
    }

    // När användaren har loggat in hos den externa leverantören och skickats tillbaka till applikationen fortsätter flödet i ExternalLoginCallback.
    [HttpGet("external-login-callback")]
    public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null, string? remoteError = null)
    {
        if (!string.IsNullOrWhiteSpace(remoteError))
        {
            TempData["ErrorMessage"] = $"External provider error: {remoteError}";
            return RedirectToAction(nameof(SignIn), new { returnUrl });
        }

        // Hämtar den externa inloggningsinformationen som Identity tagit emot från GitHub efter att användaren skickats tillbaka till applikationen.
        var info = await signInManager.GetExternalLoginInfoAsync();
        if (info == null)
        {
            TempData["ErrorMessage"] = "Unable to load external login information";
            return RedirectToAction(nameof(SignIn), new { returnUrl });
        }

        // Hämtar information om den externa inloggningen från Identity, till exempel provider, provider key och claims.
        var signInResult = await signInManager.ExternalLoginSignInAsync(
            info.LoginProvider,
            info.ProviderKey,
            isPersistent: false,
            bypassTwoFactor: true);

        // Hämtar e-postadressen från den externa leverantörens claims. Den används för att hitta eller skapa ett lokalt användarkonto.
        var email = info.Principal.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrWhiteSpace(email))
        {
            TempData["ErrorMessage"] = "No email address was returned from GitHub";
            return RedirectToAction(nameof(Index), new { returnUrl });
        }

        var fullName = info.Principal.FindFirstValue(ClaimTypes.Name);
        var avatarUrl = info.Principal.FindFirstValue("urn:github:picture");
        var githubLogin = info.Principal.FindFirstValue("urn:github:login");
        // Försöker hitta en befintlig lokal användare i databasen med samma e-postadress.
        var user = await userManager.FindByEmailAsync(email);

        //Om användaren är ny skapas kontot i databasen och användaren får rollen Member som standard.
        if (user == null)
        {
            string? firstName = null;
            string? lastName = null;

            if (!string.IsNullOrWhiteSpace(fullName))
            {
                var parts = fullName.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                firstName = parts.ElementAtOrDefault(0);
                lastName = parts.ElementAtOrDefault(1);
            }
            else
            {
                firstName = githubLogin;
            }

            user = AppUser.Create(email, true, firstName, lastName, avatarUrl);

            var createResult = await userManager.CreateAsync(user);
            if (!createResult.Succeeded)
            {
                TempData["ErrorMessage"] = "Unable to create local account.";
                return RedirectToAction(nameof(Index), new { returnUrl });
            }

            await userManager.AddToRoleAsync(user, "Member");
        }
        else
        {
            if (string.IsNullOrWhiteSpace(user.ImageUrl) && !string.IsNullOrWhiteSpace(avatarUrl))
            {
                user.ImageUrl = avatarUrl;
                await userManager.UpdateAsync(user);
            }
        }

        if (signInResult.Succeeded)
            return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl) : Redirect("/");

        // Kopplar GitHub-inloggningen som kom från den externa leverantören till den lokala användaren i Identity.
        var addLoginResult = await userManager.AddLoginAsync(user, info);
        if (!addLoginResult.Succeeded)
        {
            TempData["ErrorMessage"] = "Unable to connect GitHub login to local account.";
            return RedirectToAction(nameof(Index), new { returnUrl });
        }

        // Loggar in användaren lokalt efter att kontot skapats eller kopplats klart.
        await signInManager.SignInAsync(user, false);

        // Skickar användaren vidare till returnUrl om den är lokal, annars till startsidan.
        return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl) : Redirect("/");
    }
}
