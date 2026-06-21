using System.ComponentModel.DataAnnotations;

namespace Locatic.Domain;

public sealed class Marque
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Le nom est obligatoire."), StringLength(80)]
    public string Nom { get; set; } = string.Empty;
    [StringLength(80), Display(Name = "Pays d'origine")]
    public string? PaysOrigine { get; set; }
    public ICollection<Modele> Modeles { get; set; } = new List<Modele>();
}

public sealed class Modele
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Le nom est obligatoire."), StringLength(80)]
    public string Nom { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage = "Choisissez une marque."), Display(Name = "Marque")]
    public int MarqueId { get; set; }
    public Marque? Marque { get; set; }
    public ICollection<Voiture> Voitures { get; set; } = new List<Voiture>();
}

public enum Carburant { Essence, Diesel, Hybride, Electrique }

public sealed class Voiture
{
    public int Id { get; set; }
    [Required(ErrorMessage = "L'immatriculation est obligatoire."), StringLength(12), Display(Name = "Immatriculation")]
    [RegularExpression(@"^[A-Za-z]{2}-\d{3}-[A-Za-z]{2}$", ErrorMessage = "Format attendu : AA-123-BB.")]
    public string Immatriculation { get; set; } = string.Empty;
    [Range(1990, 2100, ErrorMessage = "L'année doit être comprise entre 1990 et 2100."), Display(Name = "Année")]
    public int Annee { get; set; } = DateTime.Today.Year;
    [Range(typeof(decimal), "1", "10000", ErrorMessage = "Le tarif doit être positif."), Display(Name = "Tarif journalier (€)")]
    public decimal TarifJournalier { get; set; }
    [Range(1, 9, ErrorMessage = "Le nombre de places doit être compris entre 1 et 9."), Display(Name = "Nombre de places")]
    public int NombrePlaces { get; set; } = 5;
    [Display(Name = "Carburant")]
    public Carburant Carburant { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Choisissez un modèle."), Display(Name = "Modèle")]
    public int ModeleId { get; set; }
    public Modele? Modele { get; set; }
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}

public sealed class Client
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Le nom est obligatoire."), StringLength(80)]
    public string Nom { get; set; } = string.Empty;
    [Required(ErrorMessage = "Le prénom est obligatoire."), StringLength(80), Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;
    [Required(ErrorMessage = "L'email est obligatoire."), EmailAddress(ErrorMessage = "Adresse email invalide."), StringLength(150)]
    public string Email { get; set; } = string.Empty;
    [Phone(ErrorMessage = "Numéro de téléphone invalide."), StringLength(20), Display(Name = "Téléphone")]
    public string? Telephone { get; set; }
    public string NomComplet => $"{Prenom} {Nom}";
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}

public sealed class Reservation
{
    public int Id { get; set; }
    [DataType(DataType.Date), Display(Name = "Date de début")]
    public DateTime DateDebut { get; set; } = DateTime.Today;
    [DataType(DataType.Date), Display(Name = "Date de fin")]
    public DateTime DateFin { get; set; } = DateTime.Today.AddDays(1);
    [Range(1, int.MaxValue, ErrorMessage = "Choisissez un client."), Display(Name = "Client")]
    public int ClientId { get; set; }
    public Client? Client { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Choisissez une voiture."), Display(Name = "Voiture")]
    public int VoitureId { get; set; }
    public Voiture? Voiture { get; set; }
    public int NombreJours => Math.Max(1, (DateFin.Date - DateDebut.Date).Days + 1);
    public decimal Montant => NombreJours * (Voiture?.TarifJournalier ?? 0);
}
