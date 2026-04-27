# Challenger (ESP-H26-CharlesAntoine)

## Aperçu
**Challenger** est une application de gestion de tournois de jeux vidéos et de sport pour but de faciliter les utilisateurs à créer leur propre tournoi et à participer à des tournois

## Objectifs
- Offrir une interface simple et efficace
- Réduire les tâches manuelles répétitives
- Centraliser les données et actions clés
- Faciliter l’évolution du projet à long terme

## Fonctionnalités principales
- Gestion des éléments métier (création, consultation, mise à jour, suppression)
- Tableau de bord synthétique pour le suivi
- Recherche et filtrage des données
- Validation des entrées utilisateur
- Gestion des états et retours visuels (succès, erreur, chargement)

## Architecture (vue d’ensemble)
L’application est organisée autour de couches séparées pour améliorer la lisibilité et la maintenabilité :
- **Interface** : composants visuels et interactions utilisateur
- **Logique applicative** : règles métier et traitements
- **Accès aux données** : communication avec la source de données/API

## Structure du projet
```text
ESP-H26-CharlesAntoine/
├─ backend/
│  ├─ ApplicationTests
│  ├─ ESP.Application
│  │  ├─ DTOS/ 
│  │  ├─ Exceptions/ 
│  │  ├─ Interfaces/ 
│  │  ├─ Mappings/ 
│  │  ├─ Services/ 
│  │  ├─ UseCases/ 
│  │  └─Validators/ 
│  ├─ ESP.Domain
│  │  ├─ Entities/ 
│  │  └─ Interface/Repositories 
│  ├─ ESP.Infrastructure
│  │  ├─ Data/ 
│  │  ├─ Migrations/MySQL
│  │  ├─ Provider/  
│  │  └─ Repositories/ 
│  ├─ ESP.WebAPI
│  │  └─ Controllers/ 
│  └─ README.md/
├─ frontend/
│  ├─ .github/workflows
│  ├─ dist
│  ├─ src/
│  │  ├─ components/ 
│  │  ├─ models/
│  │  ├─ assets/fonts
│  │  ├─ layout/
│  │  └─ views/
│  └─ README.MD
└─ README.md
```

## Cas d’utilisation
- Suivre et gérer les entités principales du projet
- Consulter rapidement les informations utiles
- Exécuter les actions courantes depuis une interface unique

## État du projet
Projet en développement actif.  
Les fonctionnalités évoluent de manière itérative selon les priorités.

## Auteur
Charles-Antoine

## Licence
À définir.