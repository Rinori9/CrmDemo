import { lazy } from 'react';
import { Navigate, Route, Routes, useLocation } from 'react-router-dom';
import AppLayout from './components/layout/AppLayout';
import { Spinner } from './components/ui';
import { useAuth } from './auth/AuthContext';
import Login from './pages/Login';
import Clients from './pages/Clients';
import ClientDetails from './pages/ClientDetails';
import Projects from './pages/Projects';
import ProjectDetails from './pages/ProjectDetails';
import Tasks from './pages/Tasks';
import Meetings from './pages/Meetings';
import Users from './pages/Users';


const Dashboard = lazy(() => import('./pages/Dashboard'));

export default function App() {
  const { user, loading } = useAuth();
  const location = useLocation();

  if (loading) return <Spinner label="Restoring your session…" />;
  if (!user) {
    return (
      <Routes>
        <Route path="/login" element={<Login />} />
        <Route path="*" element={<Navigate to="/login" replace state={{ from: location.pathname }} />} />
      </Routes>
    );
  }


  return (
    <Routes>
      <Route element={<AppLayout />}>
        <Route index element={<Dashboard />} />
        <Route path="clients" element={user.role === 'Client' ? <Navigate to={`/clients/${user.clientId}`} replace /> : <Clients />} />
        <Route path="clients/:id" element={<ClientDetails />} />
        <Route path="projects" element={<Projects />} />
        <Route path="projects/:id" element={<ProjectDetails />} />
        <Route path="tasks" element={<Tasks />} />
        <Route path="meetings" element={<Meetings />} />
        {user.role === 'SuperAdmin' && <Route path="users" element={<Users />} />}
      </Route>
      <Route path="*" element={<Navigate to={location.pathname === '/login' ? location.state?.from ?? '/' : '/'} replace />} />
    </Routes>
  );
}
