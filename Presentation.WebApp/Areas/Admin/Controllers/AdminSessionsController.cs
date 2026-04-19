using Application.Abstractions.Services.Sessions;
using Application.Dtos.Sessions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.WebApp.Areas.Admin.Models;

namespace Presentation.WebApp.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
[Route("admin/sessions")]
public class AdminSessionsController(ISessionsService sessionsService) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index()
    {
        var sessions = await sessionsService.GetAllAsync();
        return View(sessions);
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        ViewData["Title"] = "Create Session";
        return View(new CreateSessionForm());
    }

    [HttpPost("create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateSessionForm form)
    {
        ViewData["Title"] = "Create Session";

        if (!ModelState.IsValid)
            return View(form);

        var dto = new CreateSessionDto
        {
            Title = form.Title,
            Description = form.Description,
            Instructor = form.Instructor,
            Category = form.Category,
            Date = DateOnly.FromDateTime(form.Date),
            StartTime = form.StartTime,
            EndTime = form.EndTime,
            MaxCapacity = form.MaxCapacity
        };

        var result = await sessionsService.CreateSessionAsync(dto);

        if (result.IsFailure)
        {
            ModelState.AddModelError(string.Empty, result.Error.message);
            return View(form);
        }

        TempData["CreateSessionMessage"] = "Session created successfully.";
        return RedirectToAction(nameof(Create));
    }


    [HttpPost("delete/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await sessionsService.DeleteSessionAsync(id);

        if (!result.IsSuccess)
        {
            TempData["Error"] = result.Error.message;
            return RedirectToAction("Index");
        }

        TempData["SessionsIndexMessage"] = "Session deleted successfully.";
        return RedirectToAction("Index");
    }

}
