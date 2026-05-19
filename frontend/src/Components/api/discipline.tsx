import type { ApiError } from "../../Models/ApiError";

const API_URL = import.meta.env.VITE_API_URL;

async function fetchAllDisciplines(){
    const response = await fetch(`${API_URL}/Discipline/getAllDisciplines`, {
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

async function fetchDisciplineById(id: number) {
    const response = await fetch(`${API_URL}/Discipline/getDisciplineById/${id}`, {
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

export { fetchAllDisciplines, fetchDisciplineById };