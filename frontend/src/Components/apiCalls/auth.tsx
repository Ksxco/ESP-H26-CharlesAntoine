import type { Login } from "../../Models/Login";
import type { User } from "../../Models/User";

const API_URL = import.meta.env.VITE_API_URL;

async function loginUser(credentials: Login) {
    try {
        const response = await fetch(`${API_URL}/Auth/login`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
            },
            body: JSON.stringify(credentials),
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur de connexion. Veuillez réessayer.");
        }
        return result; // retourne les données de l'utilisateur connecté
    } catch (error) {
        console.error("Login error:", error);
        alert("Erreur de connexion. Veuillez réessayer.");
        return null; // retourne null en cas d'erreur
    }
}

async function registerUser(userData: User) {
    try {
        const response = await fetch(`${API_URL}/Utilisateur/add`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
            },
            body: JSON.stringify(userData),
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur d'inscription. Veuillez réessayer.");
        }
        return result; // retourne les données de l'utilisateur inscrit
    } catch (error) {
        console.error("Registration error:", error);
        alert("Erreur d'inscription. Veuillez réessayer.");
        return null; // retourne null en cas d'erreur
    }
}

export { loginUser, registerUser };