# CineTrack – Movie Rental Management System

> 🇬🇧 **Summary:** CineTrack is a movie rental web application built with ASP.NET Core 8 MVC, focused on backend architecture. It uses a layered design (Controller, Service, Repository, DbContext) with a Generic Repository and Unit of Work, three SQL Server databases (Catalog, Rentals, Identity) managed with EF Core migrations, and MongoDB for customer reviews. Since a rental writes to two databases, it uses optimistic concurrency (RowVersion) to prevent double rentals, plus a compensation step if the second write fails.

---

Application web de location de films en **ASP.NET Core 8 MVC**, centrée sur l'architecture backend : couches Service et Repository, trois bases SQL Server, MongoDB, requêtes LINQ et authentification avec Identity.

Un client connecté loue un film disponible, l'administrateur gère le catalogue. L'interface est volontairement simple (Razor et Bootstrap) : le projet se concentre sur la logique serveur.

## Captures d'écran

| Catalogue | Détails et location | Espace admin |
|---|---|---|
| ![Catalogue](docs/screenshots/catalogue.png) | ![Détails](docs/screenshots/details.png) | ![Admin](docs/screenshots/admin.png) |

## Fonctionnalités

- Catalogue de films et de genres (liste, détails, création, modification, suppression)
- Tri dynamique, filtrage et pagination de la liste des films
- Inscription et connexion (ASP.NET Core Identity) avec rôles **Admin** et **Customer**
- Location d'un film par l'utilisateur connecté, page « Mes locations »
- Avis clients (note, commentaire, étiquettes) stockés dans **MongoDB**, avec calcul de la note moyenne
- **Protection contre la double location** : concurrence optimiste avec `RowVersion`
- **Location sur deux bases** : si la seconde écriture échoue, une étape de **compensation** annule la première
- Gestion des utilisateurs réservée à l'administrateur (e-mail, ville)

## Défi technique : une location, deux bases

Louer un film modifie deux bases (catalogue et locations), et il n'existe pas de transaction unique entre elles. Deux problèmes se posent :

1. **Double location simultanée** : deux clients louent le même film au même moment. Une colonne `RowVersion` sur le film permet à EF Core de détecter le conflit (`DbUpdateConcurrencyException`) : la seconde requête est refusée avec un message métier.
2. **Échec de la seconde écriture** : si la première base est mise à jour mais pas la seconde, une **compensation** annule la première écriture pour garder des données cohérentes.

## Technologies

| Domaine | Choix |
|---|---|
| Langage | C# |
| Framework | ASP.NET Core 8 MVC (Razor) |
| ORM | Entity Framework Core 8, approche Code First, migrations |
| Bases relationnelles | SQL Server (3 bases : catalogue, locations, identité) |
| Base NoSQL | MongoDB (avis clients) |
| Authentification | ASP.NET Core Identity avec rôles |
| Requêtes | LINQ (filtrage, pagination, regroupement, projections) |
| Interface | Bootstrap 5 |
| Versionnement | Git |

## Architecture

Les couches ne communiquent qu'avec celle située juste en dessous. Un contrôleur ne référence jamais un `DbContext`.

```
Controller  →  Service  →  Repository  →  DbContext  →  Base de données
(requête)      (logique     (accès aux     (EF Core)
                métier,      données)
                LINQ)
```

Patterns utilisés : **Generic Repository** et **Unit of Work**.

### Trois contextes, trois bases

| Contexte | Base | Contenu |
|---|---|---|
| `ApplicationDbContext` | CinemaDb | Movie, Genre |
| `RentalDbContext` | CinemaRentalDb | Customer, MembershipType, Rental (schéma `rental`) |
| `AppIdentityDbContext` | CinemaIdentityDb | Tables `AspNet*` (utilisateurs, rôles) |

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

## Lancement

```bash
# 1. Cloner le dépôt
git clone https://github.com/malak458/<nom-du-depot>.git
cd <nom-du-depot>

# 2. Configurer le mot de passe administrateur (User Secrets)
dotnet user-secrets init
dotnet user-secrets set "<NomDuSecret>" "<mot-de-passe-admin>"

# 3. Appliquer les migrations (une par base)
dotnet ef database update --context ApplicationDbContext
dotnet ef database update --context RentalDbContext
dotnet ef database update --context AppIdentityDbContext

# 4. Lancer l'application (MongoDB doit être démarré)
dotnet run
```

> Adapte `<nom-du-depot>` et `<NomDuSecret>` à ton projet, ainsi que les chaînes de connexion dans `appsettings.json` si besoin.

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
| 9 | Deux clients louent le même film simultanément | Une seule location acceptée (`RowVersion`) |
| 10 | La seconde écriture échoue pendant une location | La première est annulée (compensation) |

## Sécurité

- Aucun secret dans le dépôt : mot de passe administrateur dans les **User Secrets**, chaînes de connexion locales uniquement
- Si vous utilisez MongoDB Atlas ou SQL Server avec mot de passe, ne versionnez pas la chaîne de connexion

## Auteure

Projet académique réalisé dans le cadre du module *Frameworks de développement*.

- GitHub : [@malak458](https://github.com/malak458)

