using Locatic.Domain;

namespace Locatic.Tests;

public sealed class DomainTests
{
    [Fact]
    public void Reservation_CalculeLeNombreDeJoursInclusifsEtLeMontant()
    {
        var reservation = new Reservation
        {
            DateDebut = new DateTime(2026, 7, 10),
            DateFin = new DateTime(2026, 7, 12),
            Voiture = new Voiture { TarifJournalier = 50m }
        };

        Assert.Equal(3, reservation.NombreJours);
        Assert.Equal(150m, reservation.Montant);
    }

    [Fact]
    public void Client_ConstruitLeNomComplet()
    {
        var client = new Client { Prenom = "Ada", Nom = "Lovelace" };

        Assert.Equal("Ada Lovelace", client.NomComplet);
    }
}
