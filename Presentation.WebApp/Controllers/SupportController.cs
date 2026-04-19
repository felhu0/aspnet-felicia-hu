using Application.Abstractions.Services.Support;
using Application.Dtos.Support;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.WebApp.Models.Support;

namespace Presentation.WebApp.Controllers;

[Route("support")]
public class SupportController(ISupportService supportService) : Controller
{
    [HttpGet("")]
    [AllowAnonymous]
    public IActionResult Index()
    {
        ViewData["Title"] = "Customer Service";
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ContactForm model)
    {
        ViewData["Title"] = "Customer Service";

        if (!ModelState.IsValid)
            return View(model);

        var dto = new CreateSupportDto
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            Email = model.Email,
            Phone = model.Phone,
            Message = model.Message
        };

        var result = await supportService.CreateSupportRequestAsync(dto);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, "Unable to send your message right now.");
            return View(model);
        }


        TempData["Message"] = "Your message has been sent successfully.";
        return RedirectToAction("Index");
    }
}