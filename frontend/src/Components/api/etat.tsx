import type { ApiError } from "../../Models/ApiError";

const API_URL = import.meta.env.VITE_API_URL;

async function fetchAllEtats(){
    const response = await fetch(`${API_URL}/Etat/getAllEtats`, {
        method: "GET",
        headers: {
            "Content-Type": "application/json",
        },
    });
    const result = await response.json();
    if(!response.ok) {
        throw result as ApiError;
    }
    return result;
}

async function fetchEtatById(id: number) {
    const response = await fetch(`${API_URL}/Etat/getEtatById/${id}`, {
        method: "GET",
        headers: {
            "Content-Type": "application/json",
        },
    });
    const result = await response.json();
    if(!response.ok) {
        throw result as ApiError;
    }
    return result;
}

export { fetchAllEtats, fetchEtatById };