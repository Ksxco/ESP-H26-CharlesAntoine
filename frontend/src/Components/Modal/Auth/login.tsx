import { useState } from "react";
import type { Login } from "../../../Models/Login";
import type { ApiError } from "../../../Models/ApiError";
import { Button } from "@mui/material";
import { Link } from 'react-router-dom';
import { useAppDispatch } from '../../../redux/hooks';
import { loginUser } from '../../api/auth';
import styles from '../../../Components/css/auth.module.css';
import { useNotification } from "../../context/NotificationContext";

export function LoginForm({ openRegister, onClose } : { openRegister: () => void, onClose: () => void }) {
    const dispatch = useAppDispatch();
    const { show } = useNotification();

    const [fieldErrors, setFieldErrors] = useState<string[]>([]);

    const handleLogin = async (credentials: Login) => {
        setFieldErrors([]);
        try {
            await dispatch(loginUser(credentials)).unwrap();
            show("Connexion réussi", "success");
            onClose();
        } catch (error) {
            const apiError = error as ApiError;
            if(apiError.errors.length > 0) {
                setFieldErrors(apiError.errors);
            }
            show(apiError.message,"error")
        }
    };

    return (
        <>
            <div className={styles.container}>
                <div className={styles.card}>
                    <h2 className={styles.title}>Connexion</h2>

                    <form
                    className={styles.form}
                    onSubmit={(e) => {
                        e.preventDefault(); 
                        const formData = new FormData(e.currentTarget); 
                        const loginData: Login = { 
                            courriel: formData.get("email") as string, 
                            motDePasse: formData.get("password") as string
                        }; 
                        handleLogin(loginData);
                    }}
                    >
                    <div className={styles.inputGroup}>
                        <label className={styles.label}>Courriel</label>
                        <input className={styles.input} type="email" name="email" required />
                    </div>

                    <div className={styles.inputGroup}>
                        <label className={styles.label}>Mot de passe</label>
                        <input className={styles.input} type="password" name="password" required />
                    </div>

                    <Button type="submit" variant="contained" color="primary" fullWidth>
                        Se connecter
                    </Button>

                    {fieldErrors.map(
                        (error, index) => (
                            <p className={styles.error} key={index}>
                                {error}
                            </p>
                        )
                    )}

                    <Link to="#" onClick={openRegister} className={styles.switchLink}>
                        Pas de compte ? S'inscrire
                    </Link>
                    </form>
                </div>
            </div>
        </>
    );
}