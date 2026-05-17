import React, { useEffect, useState } from 'react';
import { Navigate, Route, Routes } from 'react-router';
import { useAppDispatch, useAppSelector } from './redux/hooks';
import { CircularProgress } from '@mui/material';

import {Home} from './views/home';
import {Tournaments} from './views/tournament';
import {InfoTournament} from './views/info/infoTournament';
import {Teams} from './views/team';
import {InfoTeam} from './views/info/infoTeam';
import {UserProfile} from './views/user/userProfile';
import {AdminDashboard} from './views/admin/adminDashboard';
import {AdminTournaments} from './views/admin/adminTournaments';
import {AdminTeams} from './views/admin/adminTeams';
import {AdminUsers} from './views/admin/adminUsers';

import { login, logout } from './redux/reducers';
import { refreshToken } from './Components/api/auth';
import { NotificationProvider } from './Components/context/NotificationContext';


const App: React.FC = () => {
  const authentifier = useAppSelector((state) => state.auth.accessToken) !== null;
  const isAdmin = useAppSelector((state) => state.auth.user)?.role === 'Admin';
  const dispatch = useAppDispatch();
  const [loadingAuth, setLoadingAuth] = useState(true);

  useEffect(() => {
    refreshToken().then((data) => {
      if (!data.accessToken) {
        throw new Error("No data received");
      }

      dispatch(login({ accessToken: data.accessToken }));
    }).catch(() => {
      dispatch(logout());
    }).finally(() => {
      setLoadingAuth(false);
    });
  }, [dispatch]);

  if(loadingAuth){
    return (
      <div
        style={{
          display: 'flex',
          justifyContent:
            'center',
          alignItems:
            'center',
          height: '100vh'
        }}
      >
        <CircularProgress />
      </div>
    )
  }

  return (
    <NotificationProvider>
      {loadingAuth && (
        <div style={{
          display: 'flex',
          justifyContent: 'center',
          alignItems: 'center',
          height: '100vh'
        }}>
          <CircularProgress />
        </div>
      )}
      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="tournaments">
            <Route index element={<Tournaments />} />
            <Route path=":id" element={<InfoTournament />} />
        </Route>
        <Route path="teams">
          <Route index element={<Teams />} />
          <Route path=":id" element={<InfoTeam />} />
        </Route>

        <Route path="user/profile">
          <Route index element={authentifier ? <UserProfile /> : <Navigate to="/" />} />
        </Route>

        <Route path="admin">
          <Route index element={authentifier && isAdmin ? <AdminDashboard /> : <Navigate to="/" />} />
          <Route path="tournaments" element={authentifier && isAdmin ? <AdminTournaments /> : <Navigate to="/" />} />
          <Route path="teams" element={authentifier && isAdmin ? <AdminTeams /> : <Navigate to="/" />} />
          <Route path="users" element={authentifier && isAdmin ? <AdminUsers /> : <Navigate to="/" />} />
        </Route>

        <Route path="*" element={<>404</>} />
      </Routes>
    </NotificationProvider>
  );
}

export default App;