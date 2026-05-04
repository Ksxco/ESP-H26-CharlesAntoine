import { useSelector } from "react-redux";
import type { Team } from "../../Models/Team";
import cookie from 'react-cookies';

const API_URL = import.meta.env.VITE_API_URL;
const userId = useSelector((state: any) => state.user.id);

async function fetchAllTeams() {
    try {
        const response = await fetch(`${API_URL}/Equipe/getAllEquipes`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la récupération des équipes.");
        }
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur lors de la récupération des équipes. Veuillez réessayer.");
    }
}

async function fetchTeamsByUserId(userId: number) {
    try {
        const response = await fetch(`${API_URL}/Equipe/getEquipesByUserId/${userId}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${cookie.load('token')}`
            },
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la récupération des équipes.");
        }
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur lors de la récupération des équipes. Veuillez réessayer.");
    }
}

async function fetchTeamById(teamId: number) {
    try {
        const response = await fetch(`${API_URL}/Equipe/getEquipeById/${teamId}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la récupération de l'équipe.");
        }
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur lors de la récupération de l'équipe. Veuillez réessayer.");
    }
}

async function fetchTeamsByTournamentId(tournamentId: number) {
    try {
        const response = await fetch(`${API_URL}/Equipe/getEquipesByTournoiId/${tournamentId}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la récupération des équipes du tournoi.");
        }
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur lors de la récupération des équipes du tournoi. Veuillez réessayer.");
    }
}

async function createTeam(teamData: Team) {
    try {
        const response = await fetch(`${API_URL}/Equipe/create?userId=${userId}`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${cookie.load('token')}`,
            },
            body: JSON.stringify(teamData),
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la création de l'équipe.");
        }
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur lors de la création de l'équipe. Veuillez réessayer.");
    }
}

export { fetchAllTeams, fetchTeamsByUserId, fetchTeamById, createTeam, fetchTeamsByTournamentId };