using Locatic.Application;
using Microsoft.AspNetCore.Mvc;

namespace Locatic.Web.Controllers;

public sealed class HomeController(IDashboardService service) : Controller
{
    public async Task<IActionResult> Index() => View(await service.GetStatsAsync());
    public IActionResult Error() => View();
}
