import { Button, Toolbar } from "@mui/material";
import Text from '@mui/material/Typography';
import { Link } from "react-router-dom";
import { ModalComponent } from "../../../Components/Modal";
import styles from "../../../Components/css/appbar.module.css";
import { useAppDispatch } from "../../../redux/hooks";
import { logout } from "../../../redux/reducers";
import { useSelector } from "react-redux";

export function AdminAppBar({open, setOpen, modalContent, openLogin}: {open: boolean, setOpen: (open: boolean) => void, modalContent: React.ReactNode, openLogin: () => void}) {
    const username = useSelector((state: any) => state.auth.user?.username);
    const isAuthenticated = useSelector((state: any) => state.auth.isAuth);
    const dispatch = useAppDispatch();

    return (
        <Toolbar className={styles.toolbar}>
            <Link to="/" className={styles.link}>
                <Text variant="h6" component="div" className={styles.linkText}>
                Challenger
                </Text>
            </Link>
            <div className={styles.navGroup}>
                <Link to="/admin/tournaments" className={styles.link}>
                <Button color="inherit">Gestion des tournois</Button>
                </Link>
                <Link to="/admin/teams" className={styles.link}>
                <Button color="inherit">Gestion des équipes</Button>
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
                        dispatch(logout());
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