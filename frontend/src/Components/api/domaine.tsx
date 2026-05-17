import type { ApiError } from "../../Models/ApiError";

const API_URL = import.meta.env.VITE_API_URL;

async function fetchAllDomaines(){
    const response = await fetch(`${API_URL}/Domaine/getAllDomaines`, {
        method: "GET",
        headers: {
            "Content-Type": "application/json",
        },
    });
    const result = await response.json();
    if (!response.ok) {
        throw result as ApiError;
    }
    return result;
}

async function fetchDomaineById(id: number) {
    const response = await fetch(`${API_URL}/Domaine/getDomaineById/${id}`, {
        method: "GET",
        headers: {
            "Content-Type": "application/json",
        },
    });
    const result = await response.json();
    if (!response.ok) {
        throw result as ApiError;
    }
    return result;
}

export { fetchAllDomaines, fetchDomaineById };