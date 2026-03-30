import type { Team } from "../../Models/Team";

const API_URL = import.meta.env.VITE_API_URL;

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
        return result; // retourne les données
    } catch (error) {
        console.error("Error fetching teams:", error);
        alert("Erreur lors de la récupération des équipes. Veuillez réessayer.");
        return []; // retourne un tableau vide en cas d'erreur
    }
}

async function fetchTeamsByUserId(userId: number) {
    try {
        const response = await fetch(`${API_URL}/Equipe/getEquipesByUserId/${userId}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${localStorage.getItem("token")}`,
            },
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la récupération des équipes.");
        }
        return result; // retourne les données des équipes
    } catch (error) {
        console.error("Error fetching teams by user ID:", error);
        alert("Erreur lors de la récupération des équipes. Veuillez réessayer.");
        return null; // retourne null en cas d'erreur
    }
}

async function createTeam(teamData: Team) {
    try {
        const response = await fetch(`${API_URL}/Equipe/create?userId=${localStorage.getItem("userId")}`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${localStorage.getItem("token")}`,
            },
            body: JSON.stringify(teamData),
        });
        console.log("Response from server:", response); // Log de la réponse brute
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la création de l'équipe.");
        }
        return result; // retourne les données de l'équipe créée
    } catch (error) {
        console.error("Error creating team:", error);
        alert("Erreur lors de la création de l'équipe. Veuillez réessayer.");
        return null; // retourne null en cas d'erreur
    }
}

export { fetchAllTeams, fetchTeamsByUserId, createTeam };