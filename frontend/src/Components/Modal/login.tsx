import { ModalComponent } from "./modal";
import Button from '@mui/material/Button';
import type { Login } from "../../Models/Login";

export function LoginModal() {

    const handleLogin = (data: Login) => {
        try {
            // Simulate API call
            console.log("Login data:", data);
            // Here you would typically call your authentication API
            alert("Connexion réussie !");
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
                    email: formData.get("email") as string,
                    password: formData.get("password") as string,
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
            </form>
        </div>
    );

    return <ModalComponent trigger={<Button color="inherit">Login</Button>} content={content} />;
}