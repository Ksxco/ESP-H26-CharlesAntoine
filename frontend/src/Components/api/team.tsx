import { useSelector } from "react-redux";
import type { Team } from "../../Models/Team";
import type { ApiError } from "../../Models/ApiError";

const API_URL = import.meta.env.VITE_API_URL;

async function fetchAllTeams() {
    const response = await fetch(`${API_URL}/Equipe/getAllEquipes`, {
        method: "GET",
        headers: {
            "Content-Type": "application/json"
        },
    });
    const result = await response.json();
    if (!response.ok) {
        throw result as ApiError;
    }
    return result;
}

async function fetchTeamsByUserId(userId: number) {
    const response = await fetch(`${API_URL}/Equipe/getEquipesByUserId/${userId}`, {
        method: "GET",
        headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${useSelector((state: any) => state.auth.accessToken)}`
        },
    });
    const result = await response.json();
    if (!response.ok) {
        throw result as ApiError;
    }
    return result;
}

async function fetchTeamById(teamId: number) {
    const response = await fetch(`${API_URL}/Equipe/getEquipeById/${teamId}`, {
        method: "GET",
        headers: {
            "Content-Type": "application/json"
        },
    });
    const result = await response.json();
    if (!response.ok) {
        throw result as ApiError;
    }
    return result;
}

async function fetchTeamsByTournamentId(tournamentId: number) {
    const response = await fetch(`${API_URL}/Equipe/getEquipesByTournamentId/${tournamentId}`, {
        method: "GET",
        headers: {
            "Content-Type": "application/json"
        },
    });
    const result = await response.json();
    if (!response.ok) {
        throw result as ApiError;
    }
    return result;
}

async function createTeam(teamData: Team) {
    const response = await fetch(`${API_URL}/Equipe/create?userId=${useSelector((state: any) => state.auth.user.id)}`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${useSelector((state: any) => state.auth.accessToken)}`,
        },
        body: JSON.stringify(teamData),
    });
    const result = await response.json();
    if (!response.ok) {
        throw new Error(result.message || "Erreur lors de la création de l'équipe.");
    }
    return result;
}

async function updateTeam(teamId: number, teamData: Team) {
    const response = await fetch(`${API_URL}/Equipe/update/${teamId}?userId=${useSelector((state: any) => state.auth.user.id)}`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${useSelector((state: any) => state.auth.accessToken)}`,
        },
        body: JSON.stringify(teamData),
    });
    const result = await response.json();
    if (!response.ok) {
        throw result as ApiError;
    }
    return result;
}

async function deleteTeam(teamId: number) {
    const response = await fetch(`${API_URL}/Equipe/delete/${teamId}?userId=${useSelector((state: any) => state.auth.user.id)}`, {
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

export { 
    fetchAllTeams,
    fetchTeamsByUserId,
    fetchTeamById,
    fetchTeamsByTournamentId,
    createTeam,
    updateTeam,
    deleteTeam
};