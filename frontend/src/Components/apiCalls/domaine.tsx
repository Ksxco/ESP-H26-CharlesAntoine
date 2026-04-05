const API_URL = import.meta.env.VITE_API_URL;

async function fetchAllDomaines(){
    try {
        const response = await fetch(`${API_URL}/Domaine/getAllDomaines`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json",
            },
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la récupération des domaines.");
        }
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur lors de la récupération des domaines. Veuillez réessayer.");
    }
}

async function fetchDomaineById(id: number) {
    try {
        const response = await fetch(`${API_URL}/Domaine/getDomaineById/${id}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json",
            },
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la récupération du domaine.");
        }
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur lors de la récupération du domaine. Veuillez réessayer.");
    }
}

export { fetchAllDomaines, fetchDomaineById };