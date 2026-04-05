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
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur lors de la récupération des états. Veuillez réessayer.");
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
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur lors de la récupération de l'état. Veuillez réessayer.");
    }
}

export { fetchAllEtats, fetchEtatById };