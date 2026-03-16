import Button from '@mui/material/Button';
import type { User } from "../../../Models/User";
import { Link } from 'react-router';

const API_URL = import.meta.env.VITE_API_URL;

export function RegisterForm({ openLogin } : { openLogin: () => void }) {

    const handleRegister = (data: User) => {
        try {
            fetch(`${API_URL}/Utilisateur/add`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                },
                body: JSON.stringify(data),
            }).then(response => {
                if (!response.ok) {
                    return response.json().then(result => {
                        throw new Error(result.message || "Erreur d'inscription. Veuillez réessayer.");
                    });
                }
                openLogin();
            }).catch(error => {
                console.error("Registration error:", error);
                alert("Erreur d'inscription. Veuillez réessayer.");
            });
        } catch (error) {
            console.error("Registration error:", error);
            alert("Erreur d'inscription. Veuillez réessayer.");
        }
    };

    const content = (
        <div style={{ display: "flex", flexDirection: "column", gap: "1rem", padding: "2rem", borderRadius: "8px" }}>
            <h2 style={{ textAlign: "center" }}>Inscription</h2>
            <form onSubmit={(e) => {
                e.preventDefault();
                const formData = new FormData(e.currentTarget);
                const registerData: User = {
                    id: 0, // L'ID sera généré par le backend
                    nomUtilisateur: formData.get("username") as string,
                    nom: formData.get("lastName") as string,
                    prenom: formData.get("firstName") as string,
                    adresse: formData.get("address") as string,
                    ville: formData.get("city") as string,
                    province: formData.get("province") as string,
                    telephone: formData.get("phone") as string,
                    courriel: formData.get("email") as string,
                    motDePasse: formData.get("password") as string,
                    isAdmin: false, // Par défaut, les nouveaux utilisateurs ne sont pas des admins
                };
                handleRegister(registerData);
            }} style={{ display: "flex", flexDirection: "column", gap: "1rem" }}>
                <div style={{ display: "flex", flexDirection: "column", gap: "0.5rem" }}>
                    <label>Nom d'utilisateur</label>
                    <input type="text" name="username" required />
                </div>
                <div style={{ display: "flex", flexDirection: "column", gap: "0.5rem" }}>
                    <label>Prénom</label>
                    <input type="text" name="firstName" required />
                </div>
                <div style={{ display: "flex", flexDirection: "column", gap: "0.5rem" }}>
                    <label>Nom</label>
                    <input type="text" name="lastName" required />
                </div>
                <div style={{ display: "flex", flexDirection: "column", gap: "0.5rem" }}>
                    <label>Adresse (optionnel)</label>
                    <input type="text" name="address" />
                </div>
                <div style={{ display: "flex", flexDirection: "column", gap: "0.5rem" }}>
                    <label>Ville (optionnel)</label>
                    <input type="text" name="city" />
                </div>
                <div style={{ display: "flex", flexDirection: "column", gap: "0.5rem" }}>
                    <label>Province (optionnel)</label>
                    <input type="text" name="province" />
                </div>
                <div style={{ display: "flex", flexDirection: "column", gap: "0.5rem" }}>
                    <label>Téléphone (optionnel)</label>
                    <input type="tel" name="phone" />
                </div>
                <div style={{ display: "flex", flexDirection: "column", gap: "0.5rem" }}>
                    <label>Email</label>
                    <input type="email" name="email" required />
                </div>
                <div style={{ display: "flex", flexDirection: "column", gap: "0.5rem" }}>
                    <label>Mot de passe</label>
                    <input type="password" name="password" required />
                </div>
                <Button type="submit" variant="contained" color="primary" style={{ marginTop: "1rem" }}>
                    S'inscrire
                </Button>
                <Link to="#" onClick={openLogin} style={{ textAlign: "center", marginTop: "1rem" }}>
                    Déjà un compte ? Se connecter
                </Link>
            </form>
        </div>
    );

    return content;
}