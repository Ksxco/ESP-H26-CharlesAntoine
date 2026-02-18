import AppBar from '@mui/material/AppBar';
import Box from '@mui/material/Box';
import Toolbar from '@mui/material/Toolbar';
import Link from '@mui/material/Typography';
import { LoginModal } from '../../Components/Modal/login';

export default function AppBarCustom() {
  const onClickMenu = () => {
    alert("Menu clicked!");
  }

  return (
    <Box sx={{ flexGrow: 1 }}>
      <AppBar position="static">
        <Toolbar>
            <Link variant="h4" component="div" sx={{ flexGrow: 1 }} onClick={onClickMenu}>
                Challenger
            </Link>
          <LoginModal />
        </Toolbar>
      </AppBar>
    </Box>
  );
}