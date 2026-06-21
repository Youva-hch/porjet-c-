using Locatic.Application;
using Locatic.Domain;
using Microsoft.EntityFrameworkCore;

namespace Locatic.Infrastructure;

public sealed class LocaticRepository(LocaticDbContext db) : ILocaticRepository
{
    public Task<List<Marque>> GetMarquesAsync() => db.Marques.Include(x => x.Modeles).OrderBy(x => x.Nom).AsNoTracking().ToListAsync();
    public Task<List<Modele>> GetModelesAsync() => db.Modeles.Include(x => x.Marque).OrderBy(x => x.Marque!.Nom).ThenBy(x => x.Nom).AsNoTracking().ToListAsync();
    public Task<List<Voiture>> GetVoituresAsync() => db.Voitures.Include(x => x.Modele).ThenInclude(x => x!.Marque).OrderBy(x => x.Immatriculation).AsNoTracking().ToListAsync();
    public Task<Voiture?> GetVoitureAsync(int id) => db.Voitures.Include(x => x.Modele).ThenInclude(x => x!.Marque).Include(x => x.Reservations).FirstOrDefaultAsync(x => x.Id == id);
    public Task<List<Client>> GetClientsAsync() => db.Clients.OrderBy(x => x.Nom).ThenBy(x => x.Prenom).AsNoTracking().ToListAsync();
    public Task<List<Reservation>> GetReservationsAsync() => db.Reservations.Include(x => x.Client).Include(x => x.Voiture).ThenInclude(x => x!.Modele).ThenInclude(x => x!.Marque).OrderByDescending(x => x.DateDebut).AsNoTracking().ToListAsync();
    public Task<bool> ImmatriculationExistsAsync(string value, int? exceptId = null) => db.Voitures.AnyAsync(x => x.Immatriculation == value && (!exceptId.HasValue || x.Id != exceptId));
    public Task<bool> EmailExistsAsync(string value) => db.Clients.AnyAsync(x => x.Email == value);
    public Task<bool> HasReservationOverlapAsync(int voitureId, DateTime debut, DateTime fin) => db.Reservations.AnyAsync(x => x.VoitureId == voitureId && debut <= x.DateFin && fin >= x.DateDebut);
    public Task AddAsync<T>(T entity) where T : class => db.Set<T>().AddAsync(entity).AsTask();
    public void Update<T>(T entity) where T : class => db.Set<T>().Update(entity);
    public void Remove<T>(T entity) where T : class => db.Set<T>().Remove(entity);
    public Task<int> SaveChangesAsync() => db.SaveChangesAsync();
}
