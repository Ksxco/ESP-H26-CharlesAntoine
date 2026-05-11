import type { Login } from "../../Models/Login";
import type { User } from "../../Models/User";
import { createAsyncThunk } from "@reduxjs/toolkit";
import { login } from "../../redux/reducers";

const API_URL = import.meta.env.VITE_API_URL;

const loginUser = createAsyncThunk(
    'auth/loginUser',
    async (credentials: Login, { dispatch }) => {
        try {
            const response = await fetch(`${API_URL}/Auth/login`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                },
                credentials: "include",
                body: JSON.stringify(credentials),
            });
            const result = await response.json();
            console.log("Login response:", result);
            if (!response.ok) {
                throw new Error(result.message || "Erreur de connexion. Veuillez vérifier vos identifiants.");
            }
            dispatch(login({ accessToken: result.accessToken }));
            return result;
        } catch (error) {
            throw new Error(error instanceof Error ? error.message : "Erreur de connexion. Veuillez vérifier vos identifiants.");
        }
    }
);

async function refreshToken() {
    try {
        const response = await fetch(`${API_URL}/Auth/refresh`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
            },
            credentials: "include",
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message || "Erreur de rafraîchissement du token. Veuillez vous reconnecter.");
        }
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur de rafraîchissement du token. Veuillez vous reconnecter.");
    }
}

async function logoutUser() {
    try {
        const response = await fetch(`${API_URL}/Auth/logout`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
            },
            credentials: "include",
        });
        const result = await response.json();
        if (!response.ok) {
            throw new Error(result.message ||   "Erreur de déconnexion. Veuillez réessayer.");
        }
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur de déconnexion. Veuillez réessayer.");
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
        return result;
    } catch (error) {
        throw new Error(error instanceof Error ? error.message : "Erreur d'inscription. Veuillez réessayer.");
    }
}

export { loginUser, refreshToken, logoutUser, registerUser };