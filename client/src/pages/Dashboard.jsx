import { Link } from 'react-router-dom';
import { Bar, BarChart, CartesianGrid, Cell, LabelList, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import { AlertTriangle, Building2, CalendarClock, CheckCircle2, Clock, FolderKanban } from 'lucide-react';
import ActivityList from '../components/ActivityList';
import { Empty, PageHeader, QueryView } from '../components/ui';
import { useAuth } from '../auth/AuthContext';
import { useApi } from '../api/hooks';
import { formatDateTime, humanize } from '../lib/format';


const SINGLE = ['#4f46e5'];
const RAMP = ['#a5b4fc', '#818cf8', '#4f46e5', '#312e81'];

function Stat({ label, value, icon: Icon }) {
  return (
    <div className="card flex items-center gap-4 p-5">
      <span className="grid size-11 place-items-center rounded-xl bg-indigo-50 text-indigo-600"><Icon className="size-5" /></span>
      <div>
        <p className="text-2xl font-semibold">{value}</p>
        <p className="text-sm text-slate-500">{label}</p>
      </div>
    </div>
  );
}

function ChartCard({ title, data, colors }) {
  const rows = data.map((d) => ({ ...d, name: humanize(d.name) }));
  return (
    <section className="card p-5">
      <h2 className="mb-3 font-semibold">{title}</h2>
      {rows.every((r) => r.value === 0) ? <Empty title="No data yet" /> : (
        <div className="h-56" role="img" aria-label={`${title}: ${rows.map((r) => `${r.name} ${r.value}`).join(', ')}`}>
          <ResponsiveContainer width="100%" height="100%">
            <BarChart data={rows} margin={{ top: 18, right: 4, left: -28, bottom: 0 }}>
              <CartesianGrid vertical={false} stroke="#e2e8f0" />
              <XAxis dataKey="name" tickLine={false} axisLine={false} fontSize={11} interval={0} />
              <YAxis allowDecimals={false} tickLine={false} axisLine={false} fontSize={11} />
              <Tooltip cursor={{ fill: '#f1f5f9' }} />
              <Bar dataKey="value" name="Count" radius={[4, 4, 0, 0]} maxBarSize={44}>
                {rows.map((r, i) => <Cell key={r.name} fill={colors[i % colors.length]} />)}
                <LabelList dataKey="value" position="top" fontSize={11} />
              </Bar>
            </BarChart>
          </ResponsiveContainer>
        </div>
      )}
    </section>
  );
}

export default function Dashboard() {
  const { user, isStaff } = useAuth();
  const query = useApi('/dashboard');
  return (
    <>
      <PageHeader title="Dashboard" subtitle={`Welcome back, ${user.fullName.split(' ')[0]}.`} />
      <QueryView query={query}>
        {(d) => (
          <div className="space-y-6">
            <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
              {isStaff && <Stat label="Total clients" value={d.totalClients} icon={Building2} />}
              <Stat label="Active projects" value={d.activeProjects} icon={FolderKanban} />
              <Stat label="Pending tasks" value={d.pendingTasks} icon={Clock} />
              <Stat label="Completed tasks" value={d.completedTasks} icon={CheckCircle2} />
              <Stat label="Upcoming meetings" value={d.upcomingMeetings} icon={CalendarClock} />
              <Stat label="Overdue tasks" value={d.overdueTasks} icon={AlertTriangle} />
            </div>
            <div className="grid gap-4 xl:grid-cols-3">
              <ChartCard title="Projects by status" data={d.projectStatus} colors={SINGLE} />
              <ChartCard title="Tasks by status" data={d.taskStatus} colors={SINGLE} />
              <ChartCard title="Open tasks by priority" data={d.taskPriority} colors={RAMP} />
            </div>
            <div className={`grid gap-4 ${isStaff ? 'lg:grid-cols-2' : ''}`}>
              <section className="card">
                <div className="flex justify-between border-b border-slate-100 px-5 py-4">
                  <h2 className="font-semibold">Upcoming meetings</h2>
                  <Link className="link text-sm" to="/meetings">View all</Link>
                </div>
                {d.nextMeetings.length === 0 ? <Empty title="No upcoming meetings" /> : (
                  <ul className="divide-y divide-slate-100">
                    {d.nextMeetings.map((m) => (
                      <li key={m.id} className="px-5 py-3">
                        <p className="text-sm font-medium">{m.title}</p>
                        <p className="text-xs text-slate-500">{formatDateTime(m.startsAt)} · {m.clientName}{m.projectName ? ` · ${m.projectName}` : ''}</p>
                      </li>
                    ))}
                  </ul>
                )}
              </section>
              {isStaff && (
                <section className="card">
                  <h2 className="border-b border-slate-100 px-5 py-4 font-semibold">Recent activity</h2>
                  <ActivityList activities={d.recentActivities} showClient />
                </section>
              )}
            </div>
          </div>
        )}
      </QueryView>
    </>
  );
}
