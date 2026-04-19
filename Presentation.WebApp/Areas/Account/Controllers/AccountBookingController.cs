using Application.Abstractions.Services.Booking;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Presentation.WebApp.Areas.Account.Controllers;


[Area("Account")]
[Authorize]
[Route("account/accountbookings")]
public class AccountBookingController(IBookingService bookingService) : Controller
{
    [HttpGet("")]
    [HttpGet("Index")]
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var bookings = await bookingService.GetUserBookingsAsync(userId);

        return View(bookings);
    }

    public async Task<IActionResult> Cancel(int sessionId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var result = await bookingService.CancelBookingAsync(userId, sessionId);

        TempData["BookingMessage"] = result.IsSuccess
           ? "Booking cancelled successfully."
           : result.Error.message;

        return RedirectToAction(nameof(Index));
    }
}
