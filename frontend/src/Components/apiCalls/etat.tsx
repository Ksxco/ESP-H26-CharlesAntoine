const API_URL = import.meta.env.VITE_API_URL;

async function fetchAllEtats(){
    try {
        const response = await fetch(`${API_URL}/Etat/getAllEtats`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json",
            },
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la récupération des états.");
        }
        return result; // retourne les données des états
    } catch (error) {
        console.error("Error fetching états:", error);
        alert("Erreur lors de la récupération des états. Veuillez réessayer.");
        return []; // retourne un tableau vide en cas d'erreur
    }
}

async function fetchEtatById(id: number) {
    try {
        const response = await fetch(`${API_URL}/Etat/getEtatById/${id}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json",
            },
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la récupération de l'état.");
        }
        return result; // retourne les données de l'état
    } catch (error) {
        console.error("Error fetching etat:", error);
        alert("Erreur lors de la récupération de l'état. Veuillez réessayer.");
        return null; // retourne null en cas d'erreur
    }
}

export { fetchAllEtats, fetchEtatById };