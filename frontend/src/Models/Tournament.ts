import type { Bracket } from "./Bracket";

export interface Tournament {
    id: number;
    nom: string;
    dateDebutInscription: string;
    dateFinInscription: string;
    dateDebutTournoi: string;
    dateFinTournoi: string;
    description: string | null;
    archive: boolean | null;
    cashPrize: number | null;
    dateCreation: string | null;
    datePublication: string | null;
    responsableId: number;
    etatId: number;
    formatId: number;
    disciplineId: number;
    domaineId: number;
    bracket: Bracket | null;
    isBracketGenerated: boolean;
    listeEquipes: number[]; // IDs des équipes inscrites
}