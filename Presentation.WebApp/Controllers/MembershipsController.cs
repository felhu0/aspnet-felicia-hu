using Application.Abstractions.Services.Membership;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.WebApp.Models.Membership;
using System.Security.Claims;

namespace Presentation.WebApp.Controllers;

[Route("memberships")]
public class MembershipsController(IMembershipsService membershipsSevice) : Controller
{
    private readonly IMembershipsService _membershipsService = membershipsSevice;

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Index()
    {
        ViewData["Title"] = "Our Memberships";
        return View();
    }

    [HttpPost("join")]
    [Authorize]
    public async Task<IActionResult> Join(CreateMembership form)
    {
        if (!ModelState.IsValid)
            return View("Index");

        // Hämtar id för den inloggade användaren från Identity claims. Detta id motsvarar kolumnen Id i tabellen AspNetUsers.
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return RedirectToAction("Index", "SignIn");

        // Skickar vidare den inloggade användarens id tillsammans med vald medlemskapstyp så att medlemskapet kan kopplas till rätt användare i databasen.
        var result = await _membershipsService.CreateMembershipAsync(userId, form.MembershipType);

        if (result.IsFailure)
        {
            ModelState.AddModelError(string.Empty, result.Error.message);
            return View("Index");
        }

        TempData["SuccessMessage"] = "Your membership has been created.";
        return RedirectToAction(nameof(Index));
    }
}
