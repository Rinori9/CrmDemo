import { Suspense, useEffect, useState } from 'react';
import { NavLink, Outlet, useLocation } from 'react-router-dom';
import { Building2, CalendarDays, CheckSquare, FolderKanban, LayoutDashboard, LogOut, Menu, UserCog, X } from 'lucide-react';
import { useAuth } from '../../auth/AuthContext';
import { useToast } from '../ui/Toast';
import { errorMessage } from '../../api/client';
import { Spinner } from '../ui';

export default function AppLayout() {
  const { user, logout } = useAuth();
  const toast = useToast();
  const [open, setOpen] = useState(false);
  const { pathname } = useLocation();
  useEffect(() => setOpen(false), [pathname]);

  const links = [
    { to: '/', label: 'Dashboard', icon: LayoutDashboard },
    { to: '/clients', label: user.role === 'Client' ? 'My company' : 'Clients', icon: Building2 },
    { to: '/projects', label: 'Projects', icon: FolderKanban },
    { to: '/tasks', label: 'Tasks', icon: CheckSquare },
    { to: '/meetings', label: 'Meetings', icon: CalendarDays },
    ...(user.role === 'SuperAdmin' ? [{ to: '/users', label: 'User management', icon: UserCog }] : []),
  ];

  const signOut = () => logout().catch((e) => toast.error(errorMessage(e)));

  return (
    <div className="min-h-screen lg:pl-64">
      {open && <button className="fixed inset-0 z-20 bg-slate-900/40 lg:hidden" aria-label="Close menu" onClick={() => setOpen(false)} />}
      <aside className={`fixed inset-y-0 left-0 z-30 w-64 flex-col bg-slate-900 text-slate-300 lg:flex ${open ? 'flex' : 'hidden'}`}>
        <div className="flex h-16 items-center justify-between px-5">
          <span className="flex items-center gap-2 text-lg font-semibold text-white">
            <span className="grid size-8 place-items-center rounded-lg bg-indigo-500">R</span> Relata CRM
          </span>
          <button className="lg:hidden" aria-label="Close menu" onClick={() => setOpen(false)}><X className="size-5" /></button>
        </div>
        <nav className="flex-1 space-y-1 px-3 py-3">
          {links.map(({ to, label, icon: Icon }) => (
            <NavLink key={to} to={to} end={to === '/'}
              className={({ isActive }) => `flex items-center gap-3 rounded-lg px-3 py-2 text-sm font-medium ${isActive ? 'bg-indigo-600 text-white' : 'hover:bg-slate-800 hover:text-white'}`}>
              <Icon className="size-4" /> {label}
            </NavLink>
          ))}
        </nav>
      </aside>

      <header className="sticky top-0 z-10 flex h-16 items-center gap-3 border-b border-slate-200 bg-white/90 px-4 backdrop-blur sm:px-8">
        <button className="lg:hidden" aria-label="Open menu" onClick={() => setOpen(true)}><Menu className="size-6" /></button>
        <div className="ml-auto flex items-center gap-3">
          <div className="text-right">
            <p className="text-sm font-medium leading-tight">{user.fullName}</p>
            <p className="text-xs text-slate-500">{user.role}{user.clientName ? ` · ${user.clientName}` : ''}</p>
          </div>
          <span className="grid size-9 place-items-center rounded-full bg-indigo-100 text-sm font-semibold text-indigo-700" aria-hidden="true">
            {user.fullName.split(' ').map((p) => p[0]).slice(0, 2).join('')}
          </span>
          <button onClick={signOut} className="rounded-lg p-2 text-slate-500 hover:bg-slate-100" aria-label="Sign out" title="Sign out">
            <LogOut className="size-5" />
          </button>
        </div>
      </header>

      <main className="mx-auto max-w-7xl p-4 sm:p-8">
        <Suspense fallback={<Spinner />}><Outlet /></Suspense>
      </main>
    </div>
  );
}
