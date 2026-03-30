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
            throw new Error(result.message || "Erreur lors de la récupération des disciplines.");
        }
        return result; // retourne les données des domaines
    } catch (error) {
        console.error("Error fetching domaines:", error);
        alert("Erreur lors de la récupération des domaines. Veuillez réessayer.");
        return []; // retourne un tableau vide en cas d'erreur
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
        return result; // retourne les données du domaine
    } catch (error) {
        console.error("Error fetching domaine:", error);
        alert("Erreur lors de la récupération du domaine. Veuillez réessayer.");
        return null; // retourne null en cas d'erreur
    }
}

export { fetchAllDomaines, fetchDomaineById };