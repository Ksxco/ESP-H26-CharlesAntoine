export interface User {
    id: number;
    nomUtilisateur: string;
    nom: string;
    prenom: string;
    adresse: string;
    ville: string;
    province: string;
    telephone: string;
    courriel: string;
    motDePasse: string;
    isAdmin: boolean;
}