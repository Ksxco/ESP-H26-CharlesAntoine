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
            throw new Error(result.message || "Erreur lors de la récupération des formats.");
        }
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur lors de la récupération des formats. Veuillez réessayer.");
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
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur lors de la récupération du format. Veuillez réessayer.");
    }
}

export { fetchAllFormats, fetchFormatById };