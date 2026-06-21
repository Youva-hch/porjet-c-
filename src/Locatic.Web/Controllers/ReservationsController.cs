using Locatic.Application;
using Locatic.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Locatic.Web.Controllers;

public sealed class ReservationsController(IReservationService service, IClientService clients, IVoitureService voitures) : Controller
{
    public async Task<IActionResult> Index() => View(await service.GetAllAsync());
    public async Task<IActionResult> Creer() { await ChargerListes(); return View(new Reservation()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Creer(Reservation reservation)
    {
        if (ModelState.IsValid) { var result = await service.CreateAsync(reservation); if (result.Success) { TempData["Success"] = "Réservation enregistrée."; return RedirectToAction(nameof(Index)); } ModelState.AddModelError(string.Empty, result.Error!); }
        await ChargerListes(reservation.ClientId, reservation.VoitureId); return View(reservation);
    }
    private async Task ChargerListes(int? clientId = null, int? voitureId = null)
    {
        ViewBag.Clients = new SelectList((await clients.GetAllAsync()).Select(c => new { c.Id, Nom = c.NomComplet }), "Id", "Nom", clientId);
        ViewBag.Voitures = new SelectList((await voitures.GetAllAsync()).Select(v => new { v.Id, Nom = $"{v.Immatriculation} — {v.Modele!.Marque!.Nom} {v.Modele.Nom} ({v.TarifJournalier:0.00} €/j)" }), "Id", "Nom", voitureId);
    }
}
