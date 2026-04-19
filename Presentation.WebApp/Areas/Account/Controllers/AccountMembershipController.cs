using Application.Abstractions.Services.Membership;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.WebApp.Areas.Account.Models;
using System.Security.Claims;

namespace Presentation.WebApp.Areas.Account.Controllers;

[Area("Account")]
[Authorize]
[Route("account/[controller]")]
public class AccountMembershipController(IMembershipsService membershipsService) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "My Membership";

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Redirect("/");

        var result = await membershipsService.GetMembershipAsync(userId);

        if (result.IsFailure)
        {
            var errorViewModel = new AccountMembershipViewModel
            {
                ErrorMessage = result.Error.message
            };

            return View(errorViewModel);
        }

        var viewModel = new AccountMembershipViewModel
        {
            MembershipType = result.Value.MembershipType,
            Price = result.Value.Price,
            IsActive = result.Value.IsActive,
            Created = result.Value.Created
        };

        return View(viewModel);
    }
}
