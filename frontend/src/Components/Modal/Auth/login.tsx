import Button from '@mui/material/Button';
import type { Login } from "../../../Models/Login";
import { useNavigate } from 'react-router-dom';

const API_URL = import.meta.env.VITE_API_URL;

export function LoginForm({ openRegister } : { openRegister: () => void }) {
    const navigate = useNavigate();

    const handleLogin = (data: Login) => {
        try {
            async function login() {
                const response = await fetch(`${API_URL}/Auth/login`, {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json",
                    },
                    body: JSON.stringify(data),
                });
                const result = await response.json();
                if (!response.ok) {
                    throw new Error(result.message || "Erreur de connexion. Veuillez réessayer.");
                }
                window.localStorage.setItem("token", result.token);
                window.localStorage.setItem("Username", result.user.username);
                window.localStorage.setItem("IsAdmin", result.user.isAdmin.toString());
                navigate("/");
            }
            login();
        } catch (error) {
            console.error("Login error:", error);
            alert("Erreur de connexion. Veuillez réessayer.");
        }
    };

    const content = (
        <div style={{ display: "flex", flexDirection: "column", gap: "1rem", padding: "2rem", borderRadius: "8px" }}>
            <h2 style={{ textAlign: "center" }}>Login</h2>
            <form onSubmit={(e) => {
                e.preventDefault();
                const formData = new FormData(e.currentTarget);
                const loginData: Login = {
                    courriel: formData.get("email") as string,
                    motDePasse: formData.get("password") as string,
                };
                handleLogin(loginData);
            }} style={{ display: "flex", flexDirection: "column", gap: "1rem" }}>
                <div style={{ display: "flex", flexDirection: "column", gap: "0.5rem" }}>
                    <label>Email</label>
                    <input type="email" name="email" required />
                </div>
                <div style={{ display: "flex", flexDirection: "column", gap: "0.5rem" }}>
                    <label>Password</label>
                    <input type="password" name="password" required />
                </div>
                <Button type="submit" variant="contained" color="primary" style={{ marginTop: "1rem" }}>
                    Login
                </Button>
                <a href="#" style={{ textAlign: "center", marginTop: "1rem" }} onClick={openRegister}>
                    Pas de compte ? S'inscrire
                </a>
            </form>
        </div>
    );

    return content;
}