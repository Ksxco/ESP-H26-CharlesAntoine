export interface Team {
    id: number;
    nomEquipe: string;
    description: string;
    logoUrl: string;
    capitaineId: number;
    domaineId: number;
    listeTournois: number[]; // IDs des tournois auxquels l'équipe est inscrite
    listeMembres: number[]; // IDs des membres de l'équipe
}