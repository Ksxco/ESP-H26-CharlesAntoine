import AppBar from '@mui/material/AppBar';
import { useState } from 'react';
import { LoginForm } from '../../Components/modal/Auth/login';
import { RegisterForm } from '../../Components/modal/Auth/register';
import { useAppSelector } from '../../redux/hooks';
import styles from '../../Components/css/appbar.module.css';
import { UserAppBar } from './user';
import { AdminAppBar } from './admin';

export default function AppBarCustom() {
  const [open, setOpen] = useState(false);
  const [modalContent, setModalContent] = useState<React.ReactNode>(null);
  const isAdmin = useAppSelector((state) => state.authentifier.isAdmin);

  const openLogin = () => {
    setModalContent(<LoginForm openRegister={openRegister} />);
    setOpen(true);
  };

  const openRegister = () => {
    setModalContent(<RegisterForm openLogin={openLogin} />);
  };

  return (
    <AppBar position="static" className={styles.appBar}>
    {isAdmin ? (
        <AdminAppBar open={open} setOpen={setOpen} modalContent={modalContent} openLogin={openLogin} />
    ) : (
        <UserAppBar open={open} setOpen={setOpen} modalContent={modalContent} openLogin={openLogin} />
    )}
    </AppBar>
  );
}