import AppBar from '@mui/material/AppBar';
import Toolbar from '@mui/material/Toolbar';
import { Link } from 'react-router-dom';
import Text from '@mui/material/Typography';
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { LoginForm } from '../../Components/Modal/Auth/login';
import { RegisterForm } from '../../Components/Modal/Auth/register';
import { Button } from '@mui/material';
import { ModalComponent } from '../../Components/Modal/modal';
import { useAppDispatch, useAppSelector } from '../../redux/hooks';
import { logout } from '../../redux/reducers';

export default function AppBarCustom() {
  const [open, setOpen] = useState(false);
  const [modalContent, setModalContent] = useState<React.ReactNode>(null);
  const username = useAppSelector((state) => state.authentifier.username);
  const isAdmin = useAppSelector((state) => state.authentifier.isAdmin);
  const dispatch = useAppDispatch();
  const navigate = useNavigate();

  const openLogin = () => {
    setModalContent(<LoginForm openRegister={openRegister} />);
    setOpen(true);
  };

  const openRegister = () => {
    setModalContent(<RegisterForm openLogin={openLogin} />);
  };

  return (
    <AppBar position="static" style={{ backgroundColor: '#333' }}>
      {isAdmin ? (
        <Toolbar style={{ display: "flex", justifyContent: "space-between" }}>
            <Link to="/" style={{ color: "inherit", textDecoration: "none" }}>
                <Text variant="h6" component="div" sx={{ flexGrow: 1 }}>
                    Challenger
                </Text>
            </Link>
            <div style={{ display: "flex", gap: "1rem" }}>
                <Link to="/admin/tournaments" style={{ color: "inherit", textDecoration: "none" }}>
                    <Button color="inherit">Gestion des tournois</Button>
                </Link>
                <Link to="/admin/teams" style={{ color: "inherit", textDecoration: "none" }}>
                    <Button color="inherit">Gestion des équipes</Button>
                </Link>
            </div>
            <div style={{ display: "flex", gap: "1rem" }}>
                <Text style={{ display: "flex", alignItems: "center" }} variant="h6" component="div" sx={{ flexGrow: 1 }}>
                    {username ? `${username.toString()}` : ""}
                </Text>
                {localStorage.getItem("token") ? (
                    <div style={{ display: "flex", gap: "1rem" }}>
                        <Button color="inherit" onClick={() => {
                            dispatch(logout());
                            navigate("/");
                        }}>Se déconnecter</Button>
                    </div>
                ) : (
                <div style={{ display: "flex", gap: "1rem" }}>
                    <Button color="inherit" onClick={openLogin}>Se connecter</Button>
                </div>
                )}
            </div>
          <ModalComponent open={open} handleClose={() => setOpen(false)} content={modalContent} />
        </Toolbar>
      ) : (
        <Toolbar style={{ display: "flex", justifyContent: "space-between" }}>
            <Link to="/" style={{ color: "inherit", textDecoration: "none" }}>
                <Text variant="h6" component="div" sx={{ flexGrow: 1 }}>
                    Challenger
                </Text>
            </Link>
            <div style={{ display: "flex", gap: "1rem" }}>
                <Link to="/tournaments" style={{ color: "inherit", textDecoration: "none" }}>
                    <Button color="inherit">Tournois</Button>
                </Link>
                <Link to="/teams" style={{ color: "inherit", textDecoration: "none" }}>
                    <Button color="inherit">Équipes</Button>
                </Link>
            </div>
            <div style={{ display: "flex", gap: "1rem" }}>
                <Text style={{ display: "flex", alignItems: "center" }} variant="h6" component="div" sx={{ flexGrow: 1 }}>
                    {localStorage.getItem("token") ? `${localStorage.getItem("Username")}` : ""}
                </Text>
                {localStorage.getItem("token") ? (
                    <div style={{ display: "flex", gap: "1rem" }}>
                        <Button color="inherit" onClick={() => {
                            localStorage.removeItem("token");
                            localStorage.removeItem("Username");
                            localStorage.removeItem("IsAdmin");
                            navigate("/");
                        }}>Se déconnecter</Button>
                    </div>
                ) : (
                <div style={{ display: "flex", gap: "1rem" }}>
                    <Button color="inherit" onClick={openLogin}>Se connecter</Button>
                </div>
                )}
            </div>
          <ModalComponent open={open} handleClose={() => setOpen(false)} content={modalContent} />
        </Toolbar>
      )}
    </AppBar>
  );
}