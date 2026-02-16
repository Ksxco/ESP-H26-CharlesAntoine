import theme from './theme';
import { ThemeProvider } from '@mui/material/styles';
import { Navigate, Route, Routes } from 'react-router';
import { FormulaireLogIn } from 'views/login';
import { TableauBord } from 'views/tableau';
import Commande from 'views/commande';
import { useAppSelector } from 'redux/hooks';

const App: React.FC = () => {
  const authentifier = useAppSelector((state) => state.authentifier.authentifier);

  return (
    <ThemeProvider theme={theme}>
      <Routes>
        <Route path="/"/>
        <Route path="/dashboard" element={authentifier ? <TableauBord/> : <Navigate to='/login'/>} />
        <Route path="/orders" element={authentifier ? <Commande/> : <Navigate to='/login'/>} />
        <Route path="/login" element={authentifier ? <Navigate to='/' /> : <FormulaireLogIn />} />
        <Route path="*" element={<>404</>} />
      </Routes>
    </ThemeProvider>
  );
}

export default App;