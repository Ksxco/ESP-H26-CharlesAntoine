# Frontend - ESP-H26-CharlesAntoine

Frontend React de l'application Challenger. Cette interface permet aux utilisateurs de consulter les tournois, gérer leurs équipes, s'inscrire aux compétitions et visualiser les brackets. Elle inclut aussi des vues d'administration pour gérer les utilisateurs, tournois et équipes.

## Fonctionnalités

- Navigation entre les pages accueil, tournois, equipes, profil utilisateur et administration.
- Authentification utilisateur avec gestion du token coté client.
- Appels API centralisés vers le backend via `VITE_API_URL`.
- Gestion des tournois : consultation, création, édition, inscription et génération de bracket.
- Gestion des équipes : consultation, création et modification.
- Affichage des brackets avec composants dédiés aux rounds, matchs et équipes.
- Interface responsive basée sur React, Material UI et CSS modules.

## Technologies

- React 19
- TypeScript
- Vite
- Material UI
- Redux Toolkit et React Redux
- React Router
- jwt-decode
- ESLint
- vite-plugin-mkcert pour le HTTPS local hors CI

## Structure

```txt
frontend/
+-- index.html
+-- package.json
+-- vite.config.ts
+-- src/
|   +-- App.tsx
|   +-- main.tsx
|   +-- Components/
|   |   +-- Modal/          # modales d'authentification, equipes et tournois
|   |   +-- apiCalls/       # fonctions d'appel au backend
|   |   +-- css/            # styles globaux et modules CSS
|   |   +-- mapper/         # mapping de donnees pour le frontend
|   +-- Models/             # types TypeScript
|   +-- layout/             # layout principal, theme et appbar
|   +-- redux/              # store, hooks et reducers
|   +-- views/              # pages principales et vues admin
```

## Prérequis

- Node.js 18 ou plus récent
- npm
- Backend ASP.NET Core lance localement ou URL d'API disponible

## Configuration

Créer un fichier `.env` dans le dossier `frontend` :

```env
VITE_API_URL=https://localhost:7227/api
```

Si le backend est lance en HTTP :

```env
VITE_API_URL=http://localhost:7227/api
```

La valeur de `VITE_API_URL` est utilisée par les fichiers dans `src/Components/apiCalls`.

## Installation

```bash
cd frontend
npm install
```

## Lancement en developpement

```bash
npm run dev
```

L'application est disponible par défaut a l'adresse :

```txt
https://localhost:5173
```

Vite peut aussi afficher une autre URL si le port `5173` est deja utilisé.

## Scripts

- `npm run dev` : lance le serveur de developpement Vite.
- `npm run build` : compile TypeScript puis genere le build de production.
- `npm run lint` : execute ESLint sur le projet.
- `npm run preview` : sert localement le build de production.

## Vérification avant remise

```bash
npm run lint
npm run build
```

## Notes

- Le backend autorise l'origine `https://localhost:5173` dans sa configuration CORS.
- Le plugin `vite-plugin-mkcert` facilite l'utilisation du HTTPS en développement local.
- Les variables Vite doivent commencer par `VITE_` pour etre accessibles dans le code frontend.

## Auteur

Charles-Antoine
