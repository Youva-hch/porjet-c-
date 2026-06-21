using Locatic.Domain;

namespace Locatic.Application;

public interface ILocaticRepository
{
    Task<List<Marque>> GetMarquesAsync();
    Task<List<Modele>> GetModelesAsync();
    Task<List<Voiture>> GetVoituresAsync();
    Task<Voiture?> GetVoitureAsync(int id);
    Task<List<Client>> GetClientsAsync();
    Task<List<Reservation>> GetReservationsAsync();
    Task<bool> ImmatriculationExistsAsync(string value, int? exceptId = null);
    Task<bool> EmailExistsAsync(string value);
    Task<bool> HasReservationOverlapAsync(int voitureId, DateTime debut, DateTime fin);
    Task AddAsync<T>(T entity) where T : class;
    void Update<T>(T entity) where T : class;
    void Remove<T>(T entity) where T : class;
    Task<int> SaveChangesAsync();
}

public interface ICatalogueService
{
    Task<List<Marque>> GetMarquesAsync();
    Task<List<Modele>> GetModelesAsync();
    Task AjouterMarqueAsync(Marque marque);
    Task AjouterModeleAsync(Modele modele);
}

public interface IVoitureService
{
    Task<List<Voiture>> GetAllAsync();
    Task<Voiture?> GetAsync(int id);
    Task<(bool Success, string? Error)> CreateAsync(Voiture voiture);
    Task<(bool Success, string? Error)> UpdateAsync(Voiture voiture);
    Task<(bool Success, string? Error)> DeleteAsync(int id);
}

public interface IClientService
{
    Task<List<Client>> GetAllAsync();
    Task<(bool Success, string? Error)> CreateAsync(Client client);
}

public interface IReservationService
{
    Task<List<Reservation>> GetAllAsync();
    Task<(bool Success, string? Error)> CreateAsync(Reservation reservation);
}

public sealed record DashboardStats(int Marques, int Modeles, int Voitures, int Clients, int ReservationsEnCours);
public interface IDashboardService { Task<DashboardStats> GetStatsAsync(); }
