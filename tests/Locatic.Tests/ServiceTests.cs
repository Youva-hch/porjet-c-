using Locatic.Application;
using Locatic.Domain;

namespace Locatic.Tests;

public sealed class ServiceTests
{
    [Fact]
    public async Task ReservationService_RefuseUneDateDeFinAnterieure()
    {
        var repository = new FakeRepository();
        var service = new ReservationService(repository);

        var result = await service.CreateAsync(new Reservation
        {
            DateDebut = new DateTime(2026, 7, 12),
            DateFin = new DateTime(2026, 7, 10),
            VoitureId = 1,
            ClientId = 1
        });

        Assert.False(result.Success);
        Assert.Contains("date de fin", result.Error, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(repository.Added);
    }

    [Fact]
    public async Task VoitureService_NormaliseUneImmatriculationAvantSauvegarde()
    {
        var repository = new FakeRepository();
        var service = new VoitureService(repository);
        var voiture = new Voiture { Immatriculation = " ab-123-cd " };

        var result = await service.CreateAsync(voiture);

        Assert.True(result.Success);
        Assert.Equal("AB-123-CD", voiture.Immatriculation);
        Assert.Single(repository.Added);
        Assert.Equal(1, repository.SaveCount);
    }

    private sealed class FakeRepository : ILocaticRepository
    {
        public List<object> Added { get; } = [];
        public int SaveCount { get; private set; }

        public Task AddAsync<T>(T entity) where T : class
        {
            Added.Add(entity);
            return Task.CompletedTask;
        }

        public Task<bool> EmailExistsAsync(string value) => Task.FromResult(false);
        public Task<List<Client>> GetClientsAsync() => Task.FromResult(new List<Client>());
        public Task<List<Marque>> GetMarquesAsync() => Task.FromResult(new List<Marque>());
        public Task<List<Modele>> GetModelesAsync() => Task.FromResult(new List<Modele>());
        public Task<List<Reservation>> GetReservationsAsync() => Task.FromResult(new List<Reservation>());
        public Task<Voiture?> GetVoitureAsync(int id) => Task.FromResult<Voiture?>(null);
        public Task<List<Voiture>> GetVoituresAsync() => Task.FromResult(new List<Voiture>());
        public Task<bool> HasReservationOverlapAsync(int voitureId, DateTime debut, DateTime fin) => Task.FromResult(false);
        public Task<bool> ImmatriculationExistsAsync(string value, int? exceptId = null) => Task.FromResult(false);
        public void Remove<T>(T entity) where T : class { }
        public void Update<T>(T entity) where T : class { }

        public Task<int> SaveChangesAsync()
        {
            SaveCount++;
            return Task.FromResult(1);
        }
    }
}
