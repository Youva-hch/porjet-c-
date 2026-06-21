using Locatic.Domain;
using Microsoft.EntityFrameworkCore;

namespace Locatic.Infrastructure;

public static class DbInitializer
{
    public static async Task InitializeAsync(LocaticDbContext db)
    {
        await db.Database.MigrateAsync();
        if (await db.Marques.AnyAsync()) return;

        var renault = new Marque { Nom = "Renault", PaysOrigine = "France" };
        var peugeot = new Marque { Nom = "Peugeot", PaysOrigine = "France" };
        var bmw = new Marque { Nom = "BMW", PaysOrigine = "Allemagne" };
        var clio = new Modele { Nom = "Clio", Marque = renault };
        var modele208 = new Modele { Nom = "208", Marque = peugeot };
        var serie3 = new Modele { Nom = "Série 3", Marque = bmw };
        db.AddRange(renault, peugeot, bmw, clio, modele208, serie3);
        db.Voitures.AddRange(
            new Voiture { Immatriculation = "AB-123-CD", Annee = 2023, TarifJournalier = 49, NombrePlaces = 5, Carburant = Carburant.Essence, Modele = clio },
            new Voiture { Immatriculation = "EF-456-GH", Annee = 2024, TarifJournalier = 55, NombrePlaces = 5, Carburant = Carburant.Electrique, Modele = modele208 },
            new Voiture { Immatriculation = "IJ-789-KL", Annee = 2022, TarifJournalier = 89, NombrePlaces = 5, Carburant = Carburant.Hybride, Modele = serie3 });
        db.Clients.AddRange(
            new Client { Prenom = "Camille", Nom = "Martin", Email = "camille.martin@example.fr", Telephone = "06 12 34 56 78" },
            new Client { Prenom = "Lucas", Nom = "Bernard", Email = "lucas.bernard@example.fr", Telephone = "06 98 76 54 32" });
        await db.SaveChangesAsync();
    }
}
