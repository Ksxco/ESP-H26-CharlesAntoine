# ESP-H26 CharlesAntoine

Application web full-stack de gestion de tournois. Le projet permet de consulter, creer et administrer des tournois, des equipes et des brackets, avec une authentification utilisateur et une API ASP.NET Core.

## Fonctionnalites

- Authentification avec jetons JWT et refresh token.
- Gestion des utilisateurs, equipes, tournois, domaines, disciplines, formats et etats.
- Creation, modification, suppression et inscription aux tournois.
- Generation et affichage de brackets.
- Interface administrateur pour gerer les donnees principales.
- API documentee avec Swagger en environnement de developpement.

## Technologies

### Frontend

- React 19
- TypeScript
- Vite
- Material UI
- Redux Toolkit
- React Router
- Axios / appels HTTP via `VITE_API_URL`

### Backend

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- MySQL avec Pomelo.EntityFrameworkCore.MySql
- FluentValidation
- JWT Bearer Authentication
- Swagger / Swashbuckle
- Tests avec NUnit, Moq et coverlet

## Structure du projet

```txt
ESP-H26-CharlesAntoine/
+-- backend/
|   +-- Challenger.sln
|   +-- ESP.WebAPI/          # API ASP.NET Core, controllers, configuration
|   +-- ESP.Application/     # services, use cases, DTOs, validations, mappings
|   +-- ESP.Domain/          # entites et interfaces de repositories
|   +-- ESP.Infrastructure/  # EF Core, repositories, migrations, providers
|   +-- ApplicationTests/    # tests automatises
+-- frontend/
|   +-- src/
|   |   +-- Components/      # modals, appels API, CSS, mappers
|   |   +-- Models/          # types TypeScript
|   |   +-- layout/          # layout global et appbar
|   |   +-- redux/           # store et reducers
|   |   +-- views/           # pages utilisateur, tournoi, equipe, admin, bracket
|   +-- package.json
|   +-- vite.config.ts
+-- README.md
```

## Prerequis

- Node.js 18 ou plus recent
- npm
- .NET SDK 8
- MySQL 8 ou une base compatible
- Visual Studio 2022 ou un editeur compatible .NET, optionnel mais pratique

## Configuration

### Backend

L'API lit sa configuration depuis les fichiers `appsettings*.json`, les variables d'environnement et un fichier `.env` charge avec DotNetEnv.

Pour une configuration locale, creer un fichier `.env` dans le dossier `backend/ESP.WebAPI` ou lancer l'API avec les variables suivantes disponibles dans l'environnement :

```env
DB_SERVER=localhost
DB_PORT=3306
DB_DATABASE=challenger_dev
DB_USER=root
DB_PASSWORD=mot_de_passe
```

Adapter les valeurs selon la base de donnees locale. Eviter de commiter les mots de passe ou chaines de connexion contenant des informations sensibles.

### Frontend

Creer un fichier `.env` dans le dossier `frontend` :

```env
VITE_API_URL=https://localhost:7227/api
```

Si l'API est lancee en HTTP, utiliser plutot :

```env
VITE_API_URL=http://localhost:7227/api
```

## Installation

### Backend

```bash
cd backend
dotnet restore Challenger.sln
dotnet build Challenger.sln
```

### Frontend

```bash
cd frontend
npm install
```

## Lancement en developpement

### 1. Lancer l'API

```bash
cd backend
dotnet run --project ESP.WebAPI/ESP.API.csproj --launch-profile https
```

Endpoints locaux par defaut :

- API HTTPS : `https://localhost:7227`
- API HTTP : `http://localhost:7227`
- Swagger : `https://localhost:7227/swagger`

### 2. Lancer le frontend

Dans un second terminal :

```bash
cd frontend
npm run dev
```

L'application Vite est accessible par defaut sur :

```txt
https://localhost:5173
```

Le plugin `vite-plugin-mkcert` est utilise hors CI pour faciliter le HTTPS local.

## Tests et qualite

### Backend

```bash
cd backend
dotnet test Challenger.sln
```

### Frontend

```bash
cd frontend
npm run lint
npm run build
```

## Routes API principales

Les controllers exposent les routes sous le prefixe `/api`.

- `POST /api/Auth/login`
- `POST /api/Auth/refresh`
- `POST /api/Auth/logout`
- `POST /api/Utilisateur/add`
- `GET /api/Tournoi/getAllTournois`
- `GET /api/Tournoi/getTournoiById/{id}`
- `POST /api/Tournoi/create`
- `PUT /api/Tournoi/update`
- `DELETE /api/Tournoi/delete`
- `POST /api/Tournoi/registerTournoi`
- `POST /api/Tournoi/generateBracket`
- `GET /api/Equipe/getAllEquipes`
- `GET /api/Equipe/getEquipeById/{id}`
- `GET /api/Equipe/getEquipesByTournoiId/{tournoiId}`
- `GET /api/Equipe/getEquipesByUserId/{userId}`
- `POST /api/Equipe/create`
- `PUT /api/Equipe/update`
- `DELETE /api/Equipe/delete/{equipeId}`
- `GET /api/Format/getAllFormats`
- `GET /api/Etat/getAllEtats`
- `GET /api/Domaine/getAllDomaines`
- `GET /api/Discipline/getAllDisciplines`

La documentation Swagger est disponible lorsque `ASPNETCORE_ENVIRONMENT=Development`.

## Scripts utiles

### Frontend

- `npm run dev` : lance le serveur de developpement Vite.
- `npm run build` : compile TypeScript et genere le build de production.
- `npm run lint` : execute ESLint.
- `npm run preview` : sert localement le build de production.

### Backend

- `dotnet restore Challenger.sln` : restaure les packages NuGet.
- `dotnet build Challenger.sln` : compile la solution.
- `dotnet test Challenger.sln` : lance les tests.
- `dotnet run --project ESP.WebAPI/ESP.API.csproj --launch-profile https` : lance l'API en local.

## Auteur

Charles-Antoine
