import Button from '@mui/material/Button';
import type { User } from "../../../Models/User";
import { Link } from 'react-router';
import { registerUser } from '../../api/auth';
import styles from '../../../Components/css/auth.module.css';
import { useNotification } from '../../context/NotificationContext';
import { useState } from 'react';
import type { ApiError } from '../../../Models/ApiError';

export function RegisterForm({ openLogin } : { openLogin: () => void }) {
    const { show } = useNotification();

    const [fieldErrors, setFieldErrors] = useState<string[]>([]);

    const handleRegister = (data: User) => {
        setFieldErrors([]);
        registerUser(data)
            .then(() => {
                show("Inscription complété avec succès", "success");
                openLogin();
            })
            .catch(error => {
                const apiError = error as ApiError
                if(apiError.errors.length > 0) {
                    setFieldErrors(apiError.errors);
                }
                show(apiError.message, "error");
            });
    };

    return (
        <div className={styles.container}>
            <div className={styles.card}>
                <h2 className={styles.title}>Inscription</h2>
                <form
                className={styles.form}
                onSubmit={(e) => {
                    e.preventDefault(); 
                    const formData = new FormData(e.currentTarget); 
                    const registerData: User = { id: 0,
                        nomUtilisateur: formData.get("username") as string,
                        nom: formData.get("lastName") as string,
                        prenom: formData.get("firstName") as string,
                        adresse: formData.get("address") as string,
                        ville: formData.get("city") as string,
                        province: formData.get("province") as string,
                        telephone: formData.get("phone") as string,
                        courriel: formData.get("email") as string,
                        motDePasse: formData.get("password") as string,
                        isAdmin: false
                    }; 
                    handleRegister(registerData);
                }}
                >
                <div className={styles.sectionsContainer}>
                    {/* SECTION 1 */}
                    <div className={styles.section}>
                        <div className={styles.inputGroup}>
                            <label className={styles.label}>Prénom</label>
                            <input className={styles.input} type="text" name="firstName" required />
                        </div>

                        <div className={styles.inputGroup}>
                            <label className={styles.label}>Nom</label>
                            <input className={styles.input} type="text" name="lastName" required />
                        </div>

                        <div className={styles.inputGroup}>
                            <label className={styles.label}>Adresse</label>
                            <input className={styles.input} type="text" name="address" />
                        </div>

                        <div className={styles.inputGroup}>
                            <label className={styles.label}>Ville</label>
                            <input className={styles.input} type="text" name="city" />
                        </div>

                        <div className={styles.inputGroup}>
                            <label className={styles.label}>Province</label>
                            <input className={styles.input} type="text" name="province" />
                        </div>

                        <div className={styles.inputGroup}>
                            <label className={styles.label}>Téléphone</label>
                            <input className={styles.input} type="tel" name="phone" />
                        </div>
                    </div>

                    {/* SECTION 2 */}
                    <div className={styles.section}>
                        <div className={styles.inputGroup}>
                            <label className={styles.label}>Nom d'utilisateur</label>
                            <input className={styles.input} type="text" name="username" required />
                        </div>

                        <div className={styles.inputGroup}>
                            <label className={styles.label}>Courriel</label>
                            <input className={styles.input} type="email" name="email" required />
                        </div>

                        <div className={styles.inputGroup}>
                            <label className={styles.label}>Mot de passe</label>
                            <input className={styles.input} type="password" name="password" required />
                        </div>
                    </div>
                </div>

                {fieldErrors.map(
                    (error, index) => (
                        <p className={styles.error} key={index}>
                            {error}
                        </p>
                    )
                )}

                <Button type="submit" variant="contained" color="primary" fullWidth>
                    S'inscrire
                </Button>

                <Link to="#" onClick={openLogin} className={styles.switchLink}>
                    Déjà un compte ? Se connecter
                </Link>
                </form>
            </div>
        </div>
    );
}