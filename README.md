# CineTrack

Application web de location de films en **ASP.NET Core 8 MVC**, centrée sur l'architecture backend : couches Service et Repository, trois bases SQL Server, MongoDB, requêtes LINQ et authentification avec Identity.

Un client connecté loue un film disponible, l'administrateur gère le catalogue. L'interface est volontairement simple (Razor et Bootstrap) : le projet se concentre sur la logique serveur.

## Fonctionnalités

- Catalogue de films et de genres (liste, détails, création, modification, suppression)
- Tri dynamique et pagination de la liste des films
- Inscription et connexion (ASP.NET Core Identity) avec rôles **Admin** et **Customer**
- Location d'un film par l'utilisateur connecté, page « Mes locations »
- Avis clients (note, commentaire, étiquettes) stockés dans **MongoDB**, avec calcul de la note moyenne
- Protection contre la double location simultanée (concurrence optimiste)
- Gestion des utilisateurs réservée à l'administrateur (e-mail, ville)

## Technologies

| Domaine | Choix |
|---|---|
| Framework | ASP.NET Core 8 MVC (Razor) |
| ORM | Entity Framework Core 8, approche Code First |
| Bases relationnelles | SQL Server (3 bases : catalogue, locations, identité) |
| Base NoSQL | MongoDB (avis clients) |
| Authentification | ASP.NET Core Identity avec rôles |
| Interface | Bootstrap 5 |

## Architecture

Les couches ne communiquent qu'avec celle située juste en dessous. Un contrôleur ne référence jamais un `DbContext`.

```
Controller  →  Service  →  Repository  →  DbContext  →  Base de données
(requête)      (logique     (accès aux     (EF Core)
                métier,      données)
                LINQ)
```

### Trois contextes, trois bases

| Contexte | Base | Contenu |
|---|---|---|
| `ApplicationDbContext` | `CinemaDb` | `Movie`, `Genre` |
| `RentalDbContext` | `CinemaRentalDb` | `Customer`, `MembershipType`, `Rental` (schéma `rental`) |
| `AppIdentityDbContext` | `CinemaIdentityDb` | Tables `AspNet*` (utilisateurs, rôles) |

### Structure du projet

```
MonProjetMvc/
├── Controllers/        Contrôleurs MVC (aucun accès direct aux DbContext)
├── Models/             Entités et ApplicationUser
│   └── ViewModel/      ViewModels et enregistrements de projection
├── Data/               DbContexts, seed Identity, fichiers de seed JSON
├── Repositories/       IGenericRepository, GenericRepository, IUnitOfWork,
│                       IMovieRepository, IReviewRepository
├── Services/           IMovieService, IGenreService, IRentalService, ICustomerService
├── Areas/Identity/     Pages Identity (inscription avec ville, connexion)
├── Migrations/         Catalog/, Rental/, Identity/
└── Views/
```

## Prérequis

- [.NET SDK 8](https://dotnet.microsoft.com/download) (ou supérieur)
- SQL Server ou SQL Server LocalDB
- MongoDB Community Server en local
- L'outil EF Core : `dotnet tool install --global dotnet-ef`

## Utilisation

| URL | Accès | Description |
|---|---|---|
| `/Movie` | Public | Catalogue, tri et pagination |
| `/Movie/Details/{id}` | Public | Détails, avis, bouton « Louer » si connecté |
| `/Identity/Account/Register` | Public | Inscription (e-mail, ville, mot de passe) |
| `/Rental/MesLocations` | Connecté | Locations de l'utilisateur courant |
| `/Genre/Create`, `/Movie/Create` | Admin | Création de genres et de films |
| `/UserManagement` | Admin | Liste des utilisateurs (e-mail, ville) |

## Scénarios de test

| N° | Scénario | Résultat attendu |
|---|---|---|
| 1 | Un anonyme ouvre le catalogue | Liste affichée, pas de lien « Mes locations » |
| 2 | Un anonyme ouvre `/Rental/MesLocations` | Redirection vers la connexion |
| 3 | Inscription avec une ville | Utilisateur et client créés |
| 4 | Un client loue un film disponible | Location créée, film indisponible |
| 5 | Le même client loue le même film | Refus avec message métier |
| 6 | Un client ouvre `/Genre/Create` | Accès refusé |
| 7 | L'administrateur crée un genre | Succès |
| 8 | L'administrateur ouvre la liste des utilisateurs | E-mails et villes affichés |

## Sécurité

- Aucun secret dans le dépôt : mot de passe administrateur dans les User Secrets, chaînes de connexion locales uniquement
- Si vous utilisez MongoDB Atlas ou SQL Server avec mot de passe, ne versionnez pas la chaîne de connexion

## Auteure

Projet réalisé dans le cadre du cours *Frameworks de développement* (TP1 à TP4).
GitHub : [@malak458](https://github.com/malak458)
