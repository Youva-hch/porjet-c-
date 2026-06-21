using Locatic.Application;
using Locatic.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Locatic.Web.Controllers;

public sealed class ClientsController(IClientService service) : Controller
{
    public async Task<IActionResult> Index() => View(await service.GetAllAsync());
    public IActionResult Creer() => View(new Client());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Creer(Client client)
    {
        if (ModelState.IsValid) { var result = await service.CreateAsync(client); if (result.Success) { TempData["Success"] = "Client ajouté."; return RedirectToAction(nameof(Index)); } ModelState.AddModelError(nameof(client.Email), result.Error!); }
        return View(client);
    }
}
