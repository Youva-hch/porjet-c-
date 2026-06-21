using Locatic.Application;
using Locatic.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Locatic.Web.Controllers;

public sealed class CatalogueController(ICatalogueService service) : Controller
{
    public async Task<IActionResult> Index() => View(new CatalogueViewModel(await service.GetMarquesAsync(), await service.GetModelesAsync()));
    public IActionResult CreerMarque() => View(new Marque());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreerMarque(Marque marque)
    {
        if (!ModelState.IsValid) return View(marque);
        await service.AjouterMarqueAsync(marque); TempData["Success"] = "Marque ajoutée."; return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> CreerModele() { await ChargerMarques(); return View(new Modele()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreerModele(Modele modele)
    {
        if (!ModelState.IsValid) { await ChargerMarques(); return View(modele); }
        await service.AjouterModeleAsync(modele); TempData["Success"] = "Modèle ajouté."; return RedirectToAction(nameof(Index));
    }
    private async Task ChargerMarques() => ViewBag.Marques = new SelectList(await service.GetMarquesAsync(), "Id", "Nom");
}

public sealed record CatalogueViewModel(IReadOnlyList<Marque> Marques, IReadOnlyList<Modele> Modeles);
