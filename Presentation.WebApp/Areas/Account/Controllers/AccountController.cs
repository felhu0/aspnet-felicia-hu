using Application.Abstractions.Services.Identity;
using Application.Dtos.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.WebApp.Areas.Account.Models;
using System.Security.Claims;

namespace Presentation.WebApp.Areas.Account.Controllers;

[Area("Account")]
[Route("me")]
[Authorize]
public class AccountController(IAuthService authService, IUserService userService) : Controller
{
    public IActionResult Index() => RedirectToAction(nameof(AboutMe));

    [HttpGet("about-me")]
    public async Task<IActionResult> AboutMe()
    {
        // Hämtar userId från den inloggade användarens claims
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!string.IsNullOrWhiteSpace(userId))
        {
            // Skapar en viewModel som ska skickas till vyn
            var viewModel = new AboutMeViewModel();

            // Hämtar användarens detaljer(UserDetails) från userService
            var result = await userService.GetUserDetailsAsync(userId);

            // Om användardata finns
            if (result.Details is not null)
            {
                // Skapar ett nytt AboutMeForm objekt och fyller det med användarens uppgifter
                viewModel.AboutMeForm = new AboutMeForm
                {
                    FirstName = result.Details.FirstName ?? string.Empty,
                    LastName = result.Details.LastName ?? string.Empty,
                    Email = result.Details.Email ?? string.Empty,
                    PhoneNumber = result.Details.PhoneNumber ?? string.Empty
                };
                // Sparar profilbildens URL i viewModel
                viewModel.ProfileImageUrl = result.Details.ImageUrl;
            }

            return View(viewModel);
        }

        await authService.LogoutUserAsync();
        return Redirect("/");
    }

    [HttpPost("about-me")]
    public async Task<IActionResult> AboutMe(AboutMeViewModel viewModel)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return RedirectToAction(nameof(SignOut));

        // Hämtar befintliga användaruppgifter från databasen
        var userResult = await userService.GetUserDetailsAsync(userId);
        if (userResult.Details is null)
            RedirectToAction(nameof(SignOut));

        // Sparar nuvarande bild-URL så att den kan behållas om ingen ny bild laddas upp
        var imageUrl = userResult.Details.ImageUrl;

        // Om användaren har valt en ny profilbild
        if (viewModel.AboutMeForm.ProfileImage is not null && viewModel.AboutMeForm.ProfileImage.Length > 0)
        {
            // Sparar den nya bilden och får tillbaka sökvägen till filen
            imageUrl = await SaveProfileImageAsync(viewModel.AboutMeForm.ProfileImage);
        }

        // Skapar ett UserDetails objekt med de uppdaterade värdena från formuläret
        var userDatails = new UserDetails
            (
                userId,
                viewModel.AboutMeForm.Email,
                viewModel.AboutMeForm.FirstName,
                viewModel.AboutMeForm.LastName,
                viewModel.AboutMeForm.PhoneNumber,
                imageUrl
            );

        // Anropar servicen och skickar in de uppdaterade användaruppgifterna (userDetails) för att spara dem i databasen
        var result = await userService.UpdateUserDetailsAsync(userDatails);

        // Om servicen inte lyckades uppdatera användaren visas samma vy igen
        if (!result.Succeeded)
        {
            viewModel.ProfileImageUrl = imageUrl ?? "~/images/profile-image-avatar.png";
            return View(viewModel);
        }

        return RedirectToAction(nameof(AboutMe));
    }

    private static async Task<string> SaveProfileImageAsync(IFormFile file)
    {
        // Skapar sökvägen till mappen där profilbilder ska sparas
        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "profiles");
        // Skapar mappen om den inte redan finns
        Directory.CreateDirectory(uploadsFolder);

        var extension = Path.GetExtension(file.FileName);
        // Skapar ett unikt filnamn för att undvika krockar
        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        // Sparar filen på servern
        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/profiles/{fileName}";
    }


    [HttpPost("sign-out")]
    public async Task<IActionResult> SignOut()
    {
        await authService.LogoutUserAsync();
        return Redirect("/");
    }

    [HttpPost("delete-account")]
    public async Task<IActionResult> DeleteAccount()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Redirect("/");

        var result = await userService.DeleteUserAsync(userId);
        if (!result.Succeeded)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Unable to remove account.";
            return RedirectToAction(nameof(AboutMe));
        }

        await authService.LogoutUserAsync();
        return Redirect("/");
    }
}
