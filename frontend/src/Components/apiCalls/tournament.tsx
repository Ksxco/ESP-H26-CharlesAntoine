import type { Tournament } from "../../Models/Tournament";

const API_URL = import.meta.env.VITE_API_URL;

async function fetchAllTournaments() {
    try {
        const response = await fetch(`${API_URL}/Tournoi/getAllTournois`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json",
            },
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la récupération des tournois.");
        }
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur lors de la récupération des tournois. Veuillez réessayer.");
    }
}

async function fetchTournamentById(id: number) {
    try {
        const response = await fetch(`${API_URL}/Tournoi/getTournoiById/${id}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json",
            },
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la récupération du tournoi.");
        }
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur lors de la récupération du tournoi. Veuillez réessayer.");
    }
}

async function createTournament(tournamentData: Tournament) {
    try {
        const response = await fetch(`${API_URL}/Tournoi/create`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${localStorage.getItem("token")}`,
            },
            body: JSON.stringify(tournamentData),
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la création du tournoi.");
        }
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur lors de la création du tournoi. Veuillez réessayer.");
    }
}

async function updateTournament(tournamentData: Tournament) {
    try {
        const response = await fetch(`${API_URL}/Tournoi/update`, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${localStorage.getItem("token")}`,
            },
            body: JSON.stringify(tournamentData),
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la mise à jour du tournoi.");
        }
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur lors de la mise à jour du tournoi. Veuillez réessayer.");
    }
}

async function deleteTournament(id: number) {
    try {
        const response = await fetch(`${API_URL}/Tournoi/delete/${id}`, {
            method: "DELETE",
            headers: {
                "Authorization": `Bearer ${localStorage.getItem("token")}`,
            },
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la suppression du tournoi.");
        }
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur lors de la suppression du tournoi. Veuillez réessayer.");
    }
}

async function registerTournament(tournamentId: number, userId: number, teamId: number) {
    try {
        const response = await fetch(`${API_URL}/Tournoi/registerTournoi?tournoiId=${tournamentId}&userId=${userId}&equipeId=${teamId}`, {
            method: "POST",
            headers: {
                "Authorization": `Bearer ${localStorage.getItem("token")}`,
            },
        });

        const responseText = await response.text();
        const result = responseText ? JSON.parse(responseText) : null;

        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de l'inscription au tournoi.");
        }

        return result ?? { success: true };
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur lors de l'inscription au tournoi. Veuillez réessayer.");
    }
}

async function generateBracket(tournamentId: number, tournamentType: string) {
    try {
        const response = await fetch(`${API_URL}/Tournoi/generateBracket?tournoiId=${tournamentId}&typeBracket=${tournamentType}`, {
            method: "POST",
            headers: {
                "Authorization": `Bearer ${localStorage.getItem("token")}`,
            },
        });
        const responseText = await response.text();
        const result = responseText ? JSON.parse(responseText) : null;
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la génération de l'arbre du tournoi.");
        }
        return result ?? { success: true };
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur lors de la génération de l'arbre du tournoi. Veuillez réessayer.");
    }
}

export { 
    fetchAllTournaments, 
    fetchTournamentById, 
    createTournament,
    updateTournament, 
    deleteTournament,
    registerTournament, 
    generateBracket
};