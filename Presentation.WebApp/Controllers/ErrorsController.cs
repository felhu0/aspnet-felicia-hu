using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebApp.Controllers;

public class ErrorsController : Controller
{
    [Route("404")]
    public IActionResult Index()
    {
        return View();
    }
}
