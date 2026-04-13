import React from 'react';
import { Navigate, Route, Routes } from 'react-router';
import { useAppSelector } from './redux/hooks';

import {Home} from './views/home';
import {Tournaments} from './views/tournament';
import {InfoTournament} from './views/info/infoTournament';
import {Teams} from './views/team';
import {InfoTeam} from './views/info/infoTeam';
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
  );
}

export default App;