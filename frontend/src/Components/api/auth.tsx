import type { Login } from "../../Models/Login";
import type { User } from "../../Models/User";
import type { ApiError } from "../../Models/ApiError";
import { createAsyncThunk } from "@reduxjs/toolkit";
import { login, logout } from "../../redux/reducers";

const API_URL = import.meta.env.VITE_API_URL;

const loginUser = createAsyncThunk(
    'auth/loginUser',
    async (credentials: Login, { dispatch, rejectWithValue }) => {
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
            console.log(result);
            if(!response.ok) {
                return rejectWithValue(result as ApiError);
            }
            dispatch(login(result));
            return result;
        } catch (error) {
            return rejectWithValue({
                message:
                    "Il y a eu une erreur lors de la connexion à l'API. Veuillez réessayer plus tard.",
                errors: [],
                statusCode: 500
            } as ApiError);
        }
    }
);

async function refreshToken() {
    const response = await fetch(`${API_URL}/Auth/refresh`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        credentials: "include",
    });
    const result = await response.json();
    if(!response.ok) {
        throw result as ApiError;
    }
    return result;
}

const logoutUser = createAsyncThunk(
    'auth/logoutUser',
    async (_, { dispatch }) => {
        await fetch(`${API_URL}/Auth/logout`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
            },
            credentials: "include",
        });
        dispatch(logout());
        return true;
    }
)

async function registerUser(userData: User) {
    const response = await fetch(`${API_URL}/Utilisateur/add`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify(userData),
    });
    const result = await response.json();
    if(!response.ok) {
        throw result as ApiError;
    }
    return result;
}

export { loginUser, refreshToken, logoutUser, registerUser };