using Application.Abstractions.Services.Booking;
using Application.Abstractions.Services.Sessions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.WebApp.Models.Activity;
using System.Security.Claims;

[Route("activities")]
[Authorize]
public class ActivitiesController(ISessionsService sessionsService, IBookingService bookingService) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var sessions = await sessionsService.GetAllAsync();

        var viewModel = new ActivitiesViewModel
        {
            Activities = sessions.Select(session => new ActivityViewModel
            {
                Id = session.Id,
                Name = session.Title,
                Date = session.Date.ToDateTime(TimeOnly.MinValue),
                StartTime = session.StartTime.ToTimeSpan(),
                EndTime = session.EndTime.ToTimeSpan(),
                Instructor = session.Instructor,
                Category = session.Category
            }).ToList()
        };

        return View(viewModel);
    }

    [HttpPost("book/{sessionId}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(int sessionId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId))
        {
            TempData["ActivitiesMessage"] = "You must be logged in to book a session.";
            return RedirectToAction(nameof(Index));
        }

        var result = await bookingService.CreateBookingAsync(userId, sessionId);

        if (!result.IsSuccess)
        {
            TempData["ActivitiesMessage"] = result.Error.message;
            return RedirectToAction(nameof(Index));
        }

        TempData["ActivitiesMessage"] = "Session booked successfully.";
        return RedirectToAction(nameof(Index));
    }
}
