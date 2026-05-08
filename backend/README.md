# Backend - ESP-H26-CharlesAntoine

Backend ASP.NET Core de l'application Challenger. Il expose une API REST pour l'authentification, la gestion des utilisateurs, des équipes, des tournois et la génération de brackets.

## Fonctionnalités

- Authentification avec JWT et refresh token.
- Gestion des utilisateurs.
- Gestion des tournois : création, modification, suppression, inscription et génération de bracket.
- Gestion des equipes.
- Consultation des données de référence : domaines, disciplines, formats et états.
- Validation applicative avec FluentValidation.
- Accès aux données avec Entity Framework Core et MySQL.
- Documentation Swagger en environnement de développement.
- Limitation de requêtes sur la connexion.

## Technologies

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- Pomelo.EntityFrameworkCore.MySql
- MySQL 8
- FluentValidation
- JWT Bearer Authentication
- DotNetEnv
- Swagger / Swashbuckle
- NUnit, Moq et coverlet pour les tests

## Architecture

```txt
backend/
+-- Challenger.sln
+-- ESP.WebAPI/
|   +-- Controllers/        # endpoints HTTP
|   +-- Program.cs          # configuration de l'API
|   +-- appsettings*.json   # configuration par environnement
+-- ESP.Application/
|   +-- DTOS/               # objets de transfert
|   +-- Services/           # logique applicative
|   +-- UseCases/           # cas d'utilisation
|   +-- Validators/         # validations
|   +-- Mappings/           # conversion entites / DTOs
+-- ESP.Domain/
|   +-- Entities/           # entités du domaine
|   +-- Interfaces/         # contrats de repositories
+-- ESP.Infrastructure/
|   +-- Data/               # AppDbContext et configurations EF
|   +-- Repositories/       # accès aux données
|   +-- Migrations/         # migrations MySQL
|   +-- Provider/           # génération de tokens
+-- ApplicationTests/       # tests automatisés
```

## Prérequis

- .NET SDK 8
- MySQL 8 ou compatible
- Visual Studio 2022, Rider ou VS Code avec l'extension C#, optionnel

## Configuration

L'API charge la configuration depuis :

- `ESP.WebAPI/appsettings.json`
- `ESP.WebAPI/appsettings.{Environment}.json`
- les variables d'environnement
- un fichier `.env` chargé par DotNetEnv

Pour une configuration locale, créer un fichier `.env` dans `backend/ESP.WebAPI` :

```env
DB_SERVER=localhost
DB_PORT=3306
DB_DATABASE=challenger_dev
DB_USER=root
DB_PASSWORD=mot_de_passe
```

Adapter ces valeurs a votre base locale.

## Installation

```bash
cd backend
dotnet restore Challenger.sln
dotnet build Challenger.sln
```

## Lancement en developpement

```bash
dotnet run --project ESP.WebAPI/ESP.API.csproj --launch-profile https
```

URLs locales par défaut :

- HTTPS : `https://localhost:7227`
- HTTP : `http://localhost:7227`
- Swagger : `https://localhost:7227/swagger`

Le profil `https` definit `ASPNETCORE_ENVIRONMENT=Development`, ce qui active Swagger.

## Tests

```bash
cd backend
dotnet test Challenger.sln
```

## Routes API principales

Les routes sont exposées sous le préfixe `/api`.

### Authentification

- `POST /api/Auth/login`
- `POST /api/Auth/refresh`
- `POST /api/Auth/logout`

### Utilisateurs

- `POST /api/Utilisateur/add`

### Tournois

- `GET /api/Tournoi/getAllTournois`
- `GET /api/Tournoi/getTournoiById/{id}`
- `POST /api/Tournoi/create`
- `PUT /api/Tournoi/update`
- `DELETE /api/Tournoi/delete`
- `POST /api/Tournoi/registerTournoi`
- `POST /api/Tournoi/generateBracket`

### Équipes

- `GET /api/Equipe/getAllEquipes`
- `GET /api/Equipe/getEquipeById/{id}`
- `GET /api/Equipe/getEquipesByTournoiId/{tournoiId}`
- `GET /api/Equipe/getEquipesByUserId/{userId}`
- `POST /api/Equipe/create`
- `PUT /api/Equipe/update`
- `DELETE /api/Equipe/delete/{equipeId}`

### Données de référence

- `GET /api/Format/getAllFormats`
- `GET /api/Format/getFormatById/{id}`
- `GET /api/Etat/getAllEtats`
- `GET /api/Etat/getEtatById/{id}`
- `GET /api/Domaine/getAllDomaines`
- `GET /api/Domaine/getDomaineById/{id}`
- `GET /api/Discipline/getAllDisciplines`
- `GET /api/Discipline/getDisciplineById/{id}`

## CORS

Le backend accepte les origines suivantes :

- `https://localhost:5173`
- `https://dev.challenger.espcafortier.com`
- `https://challenger.espcafortier.com`

## Commandes utiles

- `dotnet restore Challenger.sln` : restaure les packages NuGet.
- `dotnet build Challenger.sln` : compile la solution.
- `dotnet test Challenger.sln` : lance les tests.
- `dotnet run --project ESP.WebAPI/ESP.API.csproj --launch-profile https` : lance l'API localement.

## Auteur

Charles-Antoine
