# Backend — ESP-H26-CharlesAntoine

API backend du projet **ESP-H26-CharlesAntoine**.

## 📦 Prérequis

- [Node.js](https://nodejs.org/) (v18+ recommandé)
- npm (ou yarn/pnpm)
- Base de données (selon configuration du projet)

## 🚀 Installation

```bash
# Cloner le projet
git clone <url-du-repo>
cd backend

# Installer les dépendances
npm install
```

## ⚙️ Configuration

Créer un fichier `.env` à la racine du dossier `backend` :

```env
PORT=3000
DATABASE_URL=
JWT_SECRET=
```

> Adapter les variables selon l’environnement local.

## ▶️ Lancer le projet

```bash
# Développement
npm run dev

# Production
npm run build
npm start
```

## 🧪 Tests

```bash
npm test
```

## 📁 Structure (exemple)

```txt
backend/
├─ src/
│  ├─ controllers/
│  ├─ routes/
│  ├─ services/
│  ├─ middlewares/
│  └─ app.ts
├─ tests/
├─ .env
├─ package.json
└─ README.md
```

## 🔌 Endpoints

Documenter ici les routes principales :

- `GET /health` — Vérification de l’état de l’API
- `POST /auth/login` — Authentification
- `GET /users` — Liste des utilisateurs

## 🛠️ Scripts utiles

- `npm run dev` : lance le serveur en mode développement
- `npm run build` : compile le projet
- `npm start` : lance la version production
- `npm test` : exécute les tests

## 👤 Auteur

Charles-Antoine

## 📄 Licence

Spécifier la licence du projet (ex. MIT).