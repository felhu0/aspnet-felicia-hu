using Application.Abstractions.Services.Identity;
using Microsoft.AspNetCore.Mvc;
using Presentation.WebApp.Areas.Authentication.Models;

namespace Presentation.WebApp.Areas.Authentication.Controllers;


[Area("Authentication")]
[Route("registration")]
// Här hämtas IAuthService för att controllern ska kunna kontrollera om användaren finns och hantera registreringslogik.
public class SignUpController(IAuthService authService) : Controller
{
    // Används som sessionsnyckel för att tillfälligt spara användarens e-postadress
    // mellan första steget i registreringen och steget där lösenordet anges.
    const string SessionEmailAddressKey = "SessionEmailAddressKey";

    [HttpGet("get-started")]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost("get-started")]
    public async Task<IActionResult> Index(SetEmailForm form)
    {
        if (!ModelState.IsValid)
            return View(form);

        var exists = await authService.UserExistsAsync(form.Email);
        if(exists.Succeded)
        {
            ModelState.AddModelError(nameof(form.ErrorMessage), "User already exists");
            return View(form);
        }
        // Sparar användarens e-postadress i sessionen för att kunna använda den i nästa steg av registreringen.
        HttpContext.Session.SetString(SessionEmailAddressKey, form.Email);

        return RedirectToAction(nameof(SetPassword));
    }

    [HttpGet("set-password")]
    public IActionResult SetPassword()
    {
        var email = HttpContext.Session.GetString(SessionEmailAddressKey);
        if (string.IsNullOrWhiteSpace(email))
            return RedirectToAction(nameof(Index));

        return View();
    }

    [HttpPost("set-password")]
    public async Task<IActionResult> SetPassword(SetPasswordForm form)
    {
        if (!ModelState.IsValid)
            return View(form);

        var email = HttpContext.Session.GetString(SessionEmailAddressKey);
        if (string.IsNullOrWhiteSpace(email))
            return RedirectToAction(nameof(Index));

        var created = await authService.CreateUserAsync(email, form.Password, "Member");
        if (!created.Succeded)
        {
            ModelState.AddModelError(nameof(form.ErrorMessage), created?.ErrorMessage ?? "Unable to create User");
            return View(form);
        }

        var loggedin = await authService.LoginUserAsync(email, form.Password, false);

        return RedirectToAction("Index", "SignIn");
    }
}


