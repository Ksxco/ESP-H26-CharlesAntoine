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
        return result; // retourne les données des tournois
    } catch (error) {
        console.error("Error fetching tournaments:", error);
        alert("Erreur lors de la récupération des tournois. Veuillez réessayer.");
        return []; // retourne un tableau vide en cas d'erreur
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
        return result; // retourne les données du tournoi
    } catch (error) {
        console.error("Error fetching tournament:", error);
        alert("Erreur lors de la récupération du tournoi. Veuillez réessayer.");
        return null; // retourne null en cas d'erreur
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
        console.log("Response from server:", response); // Log de la réponse brute
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la création du tournoi.");
        }
        return result; // retourne les données du tournoi créé
    } catch (error) {
        console.error("Error creating tournament:", error);
        alert("Erreur lors de la création du tournoi. Veuillez réessayer.");
        return null; // retourne null en cas d'erreur
    }
}

export { fetchAllTournaments, fetchTournamentById, createTournament };