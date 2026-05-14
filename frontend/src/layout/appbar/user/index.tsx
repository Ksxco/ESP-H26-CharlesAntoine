import { Button, Toolbar } from "@mui/material";
import Text from '@mui/material/Typography';
import { Link } from "react-router-dom";
import { ModalComponent } from "../../../Components/Modal";
import styles from "../../../Components/css/appbar.module.css";
import { useAppDispatch } from "../../../redux/hooks";
import { useSelector } from "react-redux";
import { logoutUser } from "../../../Components/api/auth";
import { useNotification } from "../../../Components/context/NotificationContext";

export function UserAppBar({open, setOpen, modalContent, openLogin}: {open: boolean, setOpen: (open: boolean) => void, modalContent: React.ReactNode, openLogin: () => void}) {
    const username = useSelector((state: any) => state.auth.user?.username);
    const isAuthenticated = useSelector((state: any) => state.auth.isAuth);
    const dispatch = useAppDispatch();
    const { show } = useNotification();

    const handleLogout = async () => {
        try {
            await dispatch(logoutUser());~
            show("Déconnexion effectuée avec succès", "success");
        } catch (error: any) {
            show(error.message, "error");
        }
    };

    return (
        <Toolbar className={styles.toolbar}>
            <Link to="/" className={styles.link}>
                <Text variant="h6" component="div" className={styles.linkText}>
                Challenger
                </Text>
            </Link>
            <div className={styles.navGroup}>
                <Link to="/tournaments" className={styles.link}>
                <Button color="inherit">Tournois</Button>
                </Link>
                <Link to="/teams" className={styles.link}>
                <Button color="inherit">Équipes</Button>
                </Link>
            </div>
            <div className={styles.navGroup}>
                <Text className={styles.userText} variant="h6" component="div">
                {username ? `${username}` : ""}
                </Text>

                {isAuthenticated ? (
                <div className={styles.navGroup}>
                    <Button
                    color="inherit"
                    onClick={() => {
                        handleLogout();
                    }}
                    >
                        Se déconnecter
                    </Button>
                </div>
                ) : (
                <div className={styles.navGroup}>
                    <Button color="inherit" onClick={openLogin}>
                        Se connecter
                    </Button>
                </div>
                )}
            </div>
            <ModalComponent open={open} handleClose={() => setOpen(false)} content={modalContent} />
        </Toolbar>
    )
}