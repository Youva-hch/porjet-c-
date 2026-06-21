using Locatic.Domain;
using Microsoft.EntityFrameworkCore;

namespace Locatic.Infrastructure;

public sealed class LocaticDbContext(DbContextOptions<LocaticDbContext> options) : DbContext(options)
{
    public DbSet<Marque> Marques => Set<Marque>();
    public DbSet<Modele> Modeles => Set<Modele>();
    public DbSet<Voiture> Voitures => Set<Voiture>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Marque>().HasIndex(x => x.Nom).IsUnique();
        modelBuilder.Entity<Voiture>().HasIndex(x => x.Immatriculation).IsUnique();
        modelBuilder.Entity<Client>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Voiture>().Property(x => x.TarifJournalier).HasPrecision(8, 2);
        modelBuilder.Entity<Modele>().HasOne(x => x.Marque).WithMany(x => x.Modeles).HasForeignKey(x => x.MarqueId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Voiture>().HasOne(x => x.Modele).WithMany(x => x.Voitures).HasForeignKey(x => x.ModeleId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Reservation>().HasOne(x => x.Client).WithMany(x => x.Reservations).HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Reservation>().HasOne(x => x.Voiture).WithMany(x => x.Reservations).HasForeignKey(x => x.VoitureId).OnDelete(DeleteBehavior.Restrict);
    }
}
