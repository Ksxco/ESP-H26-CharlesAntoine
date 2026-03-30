const API_URL = import.meta.env.VITE_API_URL;

async function fetchAllFormats(){
    try {
        const response = await fetch(`${API_URL}/Format/getAllFormats`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json",
            },
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la récupération des disciplines.");
        }
        return result; // retourne les données des formats
    } catch (error) {
        console.error("Error fetching formats:", error);
        alert("Erreur lors de la récupération des formats. Veuillez réessayer.");
        return []; // retourne un tableau vide en cas d'erreur
    }
}

async function fetchFormatById(id: number) {
    try {
        const response = await fetch(`${API_URL}/Format/getFormatById/${id}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json",
            },
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la récupération du format.");
        }
        return result; // retourne les données du format
    } catch (error) {
        console.error("Error fetching format:", error);
        alert("Erreur lors de la récupération du format. Veuillez réessayer.");
        return null; // retourne null en cas d'erreur
    }
}

export { fetchAllFormats, fetchFormatById };