import React from 'react';
import { Navigate, Route, Routes } from 'react-router';
import {Home} from './views/home';
import {Tournaments} from './views/tournaments';
import {Teams} from './views/teams';
import {UserProfile} from './views/userProfile';
import {AdminDashboard} from './views/admin/adminDashboard';
import {AdminTournaments} from './views/admin/adminTournaments';
import {AdminTeams} from './views/admin/adminTeams';
import {AdminUsers} from './views/admin/adminUsers';

const App: React.FC = () => {
  const authentifier = true;

  return (
    <Routes>
      <Route path="/" element={<Home />} />
      <Route path="/tournaments" element={<Tournaments />} />
      <Route path="/teams" element={<Teams />} />

      <Route path="user/profile">
        <Route index element={authentifier ? <UserProfile /> : <Navigate to="/" />} />
      </Route>

      <Route path="admin" element={authentifier ? <AdminDashboard /> : <Navigate to="/" />} >
        <Route index element={authentifier ? <AdminDashboard /> : <Navigate to="/" />} />
        <Route path="tournaments" element={authentifier ? <AdminTournaments /> : <Navigate to="/" />} />
        <Route path="teams" element={authentifier ? <AdminTeams /> : <Navigate to="/" />} />
        <Route path="users" element={authentifier ? <AdminUsers /> : <Navigate to="/" />} />
      </Route>

      <Route path="*" element={<>404</>} />
    </Routes>
  );
}

export default App;