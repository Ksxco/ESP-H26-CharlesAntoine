import AppBar from '@mui/material/AppBar';
import { useState } from 'react';
import { useSelector } from 'react-redux';
import { LoginForm } from '../../Components/Modal/Auth/login';
import { RegisterForm } from '../../Components/Modal/Auth/register';
import styles from '../../Components/css/appbar.module.css';
import { UserAppBar } from './user';
import { AdminAppBar } from './admin';

export default function AppBarCustom() {
  const [open, setOpen] = useState(false);
  const [modalContent, setModalContent] = useState<React.ReactNode>(null);
  const isAdmin = useSelector((state: any) => state.user.isAdmin);

  const openLogin = () => {
    setModalContent(<LoginForm openRegister={openRegister} onClose={() => setOpen(false)} />);
    setOpen(true);
  };

  const openRegister = () => {
    setModalContent(<RegisterForm openLogin={openLogin} onClose={() => setOpen(false)} />);
    setOpen(true);
  };

  return (
    <AppBar className={styles.appBar}>
    {isAdmin ? (
        <AdminAppBar open={open} setOpen={setOpen} modalContent={modalContent} openLogin={openLogin} />
    ) : (
        <UserAppBar open={open} setOpen={setOpen} modalContent={modalContent} openLogin={openLogin} />
    )}
    </AppBar>
  );
}