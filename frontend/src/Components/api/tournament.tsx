import { useSelector } from "react-redux";
import type { Tournament } from "../../Models/Tournament";
import type { ApiError } from "../../Models/ApiError";

const API_URL = import.meta.env.VITE_API_URL;

async function fetchAllTournaments() {
    const response = await fetch(`${API_URL}/Tournoi/getAllTournois`, {
        method: "GET",
        headers: {
            "Content-Type": "application/json",
        },
    });
    const result = await response.json();
    if (!response.ok) {
        throw result as ApiError;
    }
    return result;
}

async function fetchTournamentById(id: number) {
    const response = await fetch(`${API_URL}/Tournoi/getTournoiById/${id}`, {
        method: "GET",
        headers: {
            "Content-Type": "application/json",
        },
    });
    const result = await response.json();
    if (!response.ok) {
        throw result as ApiError;
    }
    return result;
}

async function createTournament(tournamentData: Tournament) {
    const response = await fetch(`${API_URL}/Tournoi/add`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${useSelector((state: any) => state.auth.accessToken)}`,
        },
        body: JSON.stringify(tournamentData),
    });
    const result = await response.json();
    if (!response.ok) {
        throw result as ApiError;
    }
    return result;
}

async function updateTournament(tournamentId: number, tournamentData: Tournament) {
    const response = await fetch(`${API_URL}/Tournoi/update/${tournamentId}`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${useSelector((state: any) => state.auth.accessToken)}`,
        },
        body: JSON.stringify(tournamentData),
    });
    const result = await response.json();
    if (!response.ok) {
        throw result as ApiError;
    }
    return result;
}

async function deleteTournament(tournamentId: number) {
    const response = await fetch(`${API_URL}/Tournoi/delete/${tournamentId}`, {
        method: "DELETE",
        headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${useSelector((state: any) => state.auth.accessToken)}`,
        },
    });
    const result = await response.json();
    if (!response.ok) {
        throw result as ApiError;
    }
    return result;
}

async function registerTournament(tournamentId: number, userId: number, teamId: number) {
    const response = await fetch(`${API_URL}/Tournoi/registerTournament?tournoiId=${tournamentId}&userId=${userId}&equipeId=${teamId}`, {
        method: "POST",
        headers: {
            "Authorization": `Bearer ${useSelector((state: any) => state.auth.accessToken)}`,
        },
    });
    const responseText = await response.text();
    const result = responseText ? JSON.parse(responseText) : null;
    if (!response.ok) {
        throw result as ApiError;
    }
    return result;
}

async function generateBracket(tournamentId: number, tournamentType: string) {
    const response = await fetch(`${API_URL}/Tournoi/generateBracket?tournoiId=${tournamentId}&typeBracket=${tournamentType}`, {
        method: "POST",
        headers: {
            "Authorization": `Bearer ${useSelector((state: any) => state.auth.accessToken)}`,
        },
    });
    const responseText = await response.text();
    const result = responseText ? JSON.parse(responseText) : null;
    if (!response.ok) {
        throw new Error(result.message || "Erreur lors de la génération de l'arbre du tournoi.");
    }
    return result;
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