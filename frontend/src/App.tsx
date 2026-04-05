import React from 'react';
import { Navigate, Route, Routes } from 'react-router';
import { useAppSelector } from './redux/hooks';

import {Home} from './views/home';
import {Tournaments} from './views/tournament';
import {InfoTournament} from './views/infoTournament';
import {Teams} from './views/team';
import {UserProfile} from './views/userProfile';
import {AdminDashboard} from './views/admin/adminDashboard';
import {AdminTournaments} from './views/admin/adminTournaments';
import {AdminTeams} from './views/admin/adminTeams';
import {AdminUsers} from './views/admin/adminUsers';


const App: React.FC = () => {
  const authentifier = useAppSelector((state) => state.authentifier.authentifier);
  const isAdmin = useAppSelector((state) => state.authentifier.isAdmin);

  return (
    <Routes>
      <Route path="/" element={<Home />} />
      <Route path="tournaments" element={<Tournaments />}>
        <Route path=":id/details" element={<InfoTournament />} />
      </Route>
      <Route path="teams" element={<Teams />} />

      <Route path="user/profile">
        <Route index element={authentifier ? <UserProfile /> : <Navigate to="/" />} />
      </Route>

      <Route path="admin" element={authentifier && isAdmin ? <AdminDashboard /> : <Navigate to="/" />} >
        <Route index element={authentifier && isAdmin ? <AdminDashboard /> : <Navigate to="/" />} />
        <Route path="tournaments" element={authentifier && isAdmin ? <AdminTournaments /> : <Navigate to="/" />} />
        <Route path="teams" element={authentifier && isAdmin ? <AdminTeams /> : <Navigate to="/" />} />
        <Route path="users" element={authentifier && isAdmin ? <AdminUsers /> : <Navigate to="/" />} />
      </Route>

      <Route path="*" element={<>404</>} />
    </Routes>
  );
}

export default App;