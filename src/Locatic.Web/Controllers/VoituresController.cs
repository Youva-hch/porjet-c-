using Locatic.Application;
using Locatic.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Locatic.Web.Controllers;

public sealed class VoituresController(IVoitureService service, ICatalogueService catalogue) : Controller
{
    public async Task<IActionResult> Index(string? recherche)
    {
        var items = await service.GetAllAsync();
        if (!string.IsNullOrWhiteSpace(recherche)) items = items.Where(v => v.Immatriculation.Contains(recherche, StringComparison.OrdinalIgnoreCase) || v.Modele!.Nom.Contains(recherche, StringComparison.OrdinalIgnoreCase) || v.Modele.Marque!.Nom.Contains(recherche, StringComparison.OrdinalIgnoreCase)).ToList();
        ViewBag.Recherche = recherche; return View(items);
    }
    public async Task<IActionResult> Details(int id) => await service.GetAsync(id) is { } v ? View(v) : NotFound();
    public async Task<IActionResult> Creer() { await ChargerModeles(); return View(new Voiture()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Creer(Voiture voiture)
    {
        if (ModelState.IsValid) { var result = await service.CreateAsync(voiture); if (result.Success) { TempData["Success"] = "Voiture ajoutée."; return RedirectToAction(nameof(Index)); } ModelState.AddModelError(nameof(voiture.Immatriculation), result.Error!); }
        await ChargerModeles(voiture.ModeleId); return View(voiture);
    }
    public async Task<IActionResult> Modifier(int id) => await service.GetAsync(id) is { } v ? await VueModifier(v) : NotFound();
    private async Task<IActionResult> VueModifier(Voiture v) { await ChargerModeles(v.ModeleId); return View(v); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Modifier(int id, Voiture voiture)
    {
        if (id != voiture.Id) return BadRequest();
        if (ModelState.IsValid) { var result = await service.UpdateAsync(voiture); if (result.Success) { TempData["Success"] = "Voiture modifiée."; return RedirectToAction(nameof(Index)); } ModelState.AddModelError(nameof(voiture.Immatriculation), result.Error!); }
        await ChargerModeles(voiture.ModeleId); return View(voiture);
    }
    public async Task<IActionResult> Supprimer(int id) => await service.GetAsync(id) is { } v ? View(v) : NotFound();
    [HttpPost, ActionName("Supprimer"), ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmerSuppression(int id)
    {
        var result = await service.DeleteAsync(id);
        if (result.Success) TempData["Success"] = "Voiture supprimée.";
        else TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Index));
    }
    private async Task ChargerModeles(int? selected = null) => ViewBag.Modeles = new SelectList((await catalogue.GetModelesAsync()).Select(m => new { m.Id, Libelle = $"{m.Marque!.Nom} — {m.Nom}" }), "Id", "Libelle", selected);
}
