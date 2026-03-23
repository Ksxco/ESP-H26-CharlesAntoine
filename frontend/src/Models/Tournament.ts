export interface Tournament {
    id: number;
    nom: string;
    dateDebutInscription: string;
    dateFinInscription: string;
    dateDebutTournoi: string;
    dateFinTournoi: string;
    description: string;
    archive: boolean;
    cashPrize: number;
    dateCreation: string;
    datePublication: string;
    responsableId: number;
    etatId: number;
    formatId: number;
    disciplineId: number;
    domaineId: number;
    listeEquipes: number[]; // IDs des équipes inscrites
}