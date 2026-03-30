const API_URL = import.meta.env.VITE_API_URL;

async function fetchAllDisciplines(){
    try {
        const response = await fetch(`${API_URL}/Discipline/getAllDisciplines`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json",
            },
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la récupération des disciplines.");
        }
        return result; // retourne les données des disciplines
    } catch (error) {
        console.error("Error fetching disciplines:", error);
        alert("Erreur lors de la récupération des disciplines. Veuillez réessayer.");
        return []; // retourne un tableau vide en cas d'erreur
    }
}

async function fetchDisciplineById(id: number) {
    try {
        const response = await fetch(`${API_URL}/Discipline/getDisciplineById/${id}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json",
            },
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur lors de la récupération de la discipline.");
        }
        return result; // retourne les données de la discipline
    } catch (error) {
        console.error("Error fetching discipline:", error);
        alert("Erreur lors de la récupération de la discipline. Veuillez réessayer.");
        return null; // retourne null en cas d'erreur
    }
}

export { fetchAllDisciplines, fetchDisciplineById };