import type { Login } from "../../../Models/Login";
import { Button } from "@mui/material";
import { Link, useNavigate } from 'react-router-dom';
import { useAppDispatch } from '../../../redux/hooks';
import { login, setToken, setUsername, setAdmin, setUserId } from '../../../redux/reducers';
import { loginUser } from '../../apiCalls/auth';
import styles from '../../../Components/css/auth.module.css';

export function LoginForm({ openRegister } : { openRegister: () => void }) {
    const dispatch = useAppDispatch();
    const navigate = useNavigate();

    const handleLogin = async (credentials: Login) => {
        loginUser(credentials).then((result) => {
            if (result) {
                dispatch(setUserId(result.user.id));
                dispatch(setToken(result.token));
                dispatch(setUsername(result.user.username));
                dispatch(setAdmin(result.user.isAdmin));
                dispatch(login());
                navigate("/");
            } else {
                alert("Échec de la connexion. Veuillez vérifier vos identifiants.");
            }
        });
    };

    return (
        <div className={styles.container}>
            <div className={styles.card}>
                <h2 className={styles.title}>Login</h2>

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
                    <label className={styles.label}>Email</label>
                    <input className={styles.input} type="email" name="email" required />
                </div>

                <div className={styles.inputGroup}>
                    <label className={styles.label}>Password</label>
                    <input className={styles.input} type="password" name="password" required />
                </div>

                <Button type="submit" variant="contained" color="primary" fullWidth>
                    Login
                </Button>

                <Link to="#" onClick={openRegister} className={styles.switchLink}>
                    Pas de compte ? S'inscrire
                </Link>
                </form>
            </div>
        </div>
    );
}