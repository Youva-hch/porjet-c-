# Locatic

Application de gestion d'une agence de location de voitures réalisée en ASP.NET Core MVC (.NET 8), Entity Framework Core et SQLite.

## Lancer le projet

Prérequis : SDK .NET 8.

```bash
dotnet restore
dotnet run --project src/Locatic.Web
```

Ouvrir ensuite l'adresse indiquée dans le terminal. La migration et les données de démonstration sont appliquées automatiquement au premier démarrage.

## Architecture

- `Locatic.Domain` : entités et validations du domaine.
- `Locatic.Application` : contrats, services et règles métier.
- `Locatic.Infrastructure` : EF Core, SQLite, repository et initialisation.
- `Locatic.Web` : contrôleurs MVC et vues Razor.

La règle métier des réservations refuse une fin antérieure au début et tout chevauchement pour une même voiture. Le montant est calculé automatiquement à partir du nombre de jours et du tarif journalier.
