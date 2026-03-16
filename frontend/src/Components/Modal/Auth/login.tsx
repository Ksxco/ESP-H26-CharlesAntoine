import Button from '@mui/material/Button';
import type { Login } from "../../../Models/Login";
import { Link, useNavigate } from 'react-router-dom';
import { useAppDispatch } from '../../../redux/hooks';
import { login, setToken, setUsername, setAdmin } from '../../../redux/reducers';

const API_URL = import.meta.env.VITE_API_URL;

export function LoginForm({ openRegister } : { openRegister: () => void }) {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();

    const handleLogin = (data: Login) => {
        try {
            async function loginAsync() {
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
                dispatch(setToken(result.token));
                dispatch(setUsername(result.username));
                dispatch(setAdmin(result.isAdmin));
                dispatch(login());
                navigate("/");
            }
            loginAsync();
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
                <Link to="#" onClick={openRegister} style={{ textAlign: "center", marginTop: "1rem" }}>
                    Pas de compte ? S'inscrire
                </Link>
            </form>
        </div>
    );

    return content;
}