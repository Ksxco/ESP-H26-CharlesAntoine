import type { ApiError } from "../../Models/ApiError";

const API_URL = import.meta.env.VITE_API_URL;

async function fetchAllFormats(){
    const response = await fetch(`${API_URL}/Format/getAllFormats`, {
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

async function fetchFormatById(id: number) {
    const response = await fetch(`${API_URL}/Format/getFormatById/${id}`, {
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

export { fetchAllFormats, fetchFormatById };