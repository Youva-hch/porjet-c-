using Locatic.Domain;

namespace Locatic.Application;

public sealed class CatalogueService(ILocaticRepository repository) : ICatalogueService
{
    public Task<List<Marque>> GetMarquesAsync() => repository.GetMarquesAsync();
    public Task<List<Modele>> GetModelesAsync() => repository.GetModelesAsync();
    public async Task AjouterMarqueAsync(Marque marque) { await repository.AddAsync(marque); await repository.SaveChangesAsync(); }
    public async Task AjouterModeleAsync(Modele modele) { await repository.AddAsync(modele); await repository.SaveChangesAsync(); }
}

public sealed class VoitureService(ILocaticRepository repository) : IVoitureService
{
    public Task<List<Voiture>> GetAllAsync() => repository.GetVoituresAsync();
    public Task<Voiture?> GetAsync(int id) => repository.GetVoitureAsync(id);
    public async Task<(bool Success, string? Error)> CreateAsync(Voiture voiture)
    {
        voiture.Immatriculation = voiture.Immatriculation.Trim().ToUpperInvariant();
        if (await repository.ImmatriculationExistsAsync(voiture.Immatriculation)) return (false, "Cette immatriculation existe déjà.");
        await repository.AddAsync(voiture); await repository.SaveChangesAsync(); return (true, null);
    }
    public async Task<(bool Success, string? Error)> UpdateAsync(Voiture voiture)
    {
        voiture.Immatriculation = voiture.Immatriculation.Trim().ToUpperInvariant();
        if (await repository.ImmatriculationExistsAsync(voiture.Immatriculation, voiture.Id)) return (false, "Cette immatriculation existe déjà.");
        repository.Update(voiture); await repository.SaveChangesAsync(); return (true, null);
    }
    public async Task<(bool Success, string? Error)> DeleteAsync(int id)
    {
        var voiture = await repository.GetVoitureAsync(id);
        if (voiture is null) return (false, "Voiture introuvable.");
        if (voiture.Reservations.Count != 0) return (false, "Suppression impossible : cette voiture possède des réservations.");
        repository.Remove(voiture); await repository.SaveChangesAsync(); return (true, null);
    }
}

public sealed class ClientService(ILocaticRepository repository) : IClientService
{
    public Task<List<Client>> GetAllAsync() => repository.GetClientsAsync();
    public async Task<(bool Success, string? Error)> CreateAsync(Client client)
    {
        client.Email = client.Email.Trim().ToLowerInvariant();
        if (await repository.EmailExistsAsync(client.Email)) return (false, "Un client utilise déjà cette adresse email.");
        await repository.AddAsync(client); await repository.SaveChangesAsync(); return (true, null);
    }
}

public sealed class ReservationService(ILocaticRepository repository) : IReservationService
{
    public Task<List<Reservation>> GetAllAsync() => repository.GetReservationsAsync();
    public async Task<(bool Success, string? Error)> CreateAsync(Reservation reservation)
    {
        reservation.DateDebut = reservation.DateDebut.Date; reservation.DateFin = reservation.DateFin.Date;
        if (reservation.DateFin < reservation.DateDebut) return (false, "La date de fin doit être postérieure ou égale à la date de début.");
        if (await repository.HasReservationOverlapAsync(reservation.VoitureId, reservation.DateDebut, reservation.DateFin))
            return (false, "Cette voiture est déjà réservée sur tout ou partie de cette période.");
        await repository.AddAsync(reservation); await repository.SaveChangesAsync(); return (true, null);
    }
}

public sealed class DashboardService(ILocaticRepository repository) : IDashboardService
{
    public async Task<DashboardStats> GetStatsAsync()
    {
        var today = DateTime.Today;
        return new((await repository.GetMarquesAsync()).Count, (await repository.GetModelesAsync()).Count,
            (await repository.GetVoituresAsync()).Count, (await repository.GetClientsAsync()).Count,
            (await repository.GetReservationsAsync()).Count(r => r.DateDebut <= today && r.DateFin >= today));
    }
}
