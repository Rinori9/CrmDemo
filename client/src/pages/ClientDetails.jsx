import { useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { Pencil, Trash2 } from 'lucide-react';
import ActivityList from '../components/ActivityList';
import MeetingTable from '../components/MeetingTable';
import TaskTable from '../components/TaskTable';
import ClientForm from '../components/forms/ClientForm';
import { Badge, Button, ConfirmDialog, DataTable, PageHeader, Pagination, Progress, QueryView } from '../components/ui';
import { useAuth } from '../auth/AuthContext';
import { useAction, useApi, useRecord } from '../api/hooks';
import { del } from '../api/client';
import { formatDate } from '../lib/format';
import { useListParams } from './useListParams';

function RelatedList({ url, clientId, children }) {
  const [params, , setPage] = useListParams({ clientId });
  const query = useApi(url, params);
  return <QueryView query={query}>{(data) => (<>{children(data.items)}<Pagination data={data} onPage={setPage} /></>)}</QueryView>;
}

const projectColumns = [
  { header: 'Project', render: (p) => <Link className="link" to={`/projects/${p.id}`}>{p.name}</Link> },
  { header: 'Manager', render: (p) => p.managerName },
  { header: 'Deadline', render: (p) => formatDate(p.deadline) },
  { header: 'Status', render: (p) => <Badge value={p.status} /> },
  { header: 'Progress', render: (p) => <Progress value={p.progress} /> },
];

export default function ClientDetails() {
  const { id } = useParams();

  return <ClientView key={id} id={id} />;
}

function ClientView({ id }) {
  const { isStaff } = useAuth();
  const navigate = useNavigate();
  const [tab, setTab] = useState('Projects');
  const [editing, setEditing] = useState(false);
  const [confirm, setConfirm] = useState(false);
  const query = useRecord(`/clients/${id}`);
  const history = useApi(`/clients/${id}/activities`, {}, { enabled: isStaff && tab === 'History' });
  const remove = useAction(() => del(`/clients/${id}`), { success: 'Client deleted', onSuccess: () => navigate('/clients', { replace: true }) });
  const tabs = ['Projects', 'Tasks', 'Meetings', ...(isStaff ? ['History'] : [])];

  
  if (remove.isSuccess) return null;

  return (
    <QueryView query={query}>
      {(c) => (
        <>
          <PageHeader title={c.companyName} subtitle={c.businessCategory}>
            {isStaff && <Button variant="secondary" icon={Pencil} onClick={() => setEditing(true)}>Edit</Button>}
            {isStaff && <Button variant="danger" icon={Trash2} onClick={() => setConfirm(true)}>Delete</Button>}
          </PageHeader>
          <dl className="card grid gap-4 p-5 sm:grid-cols-2 lg:grid-cols-3">
            {[['Status', <Badge key="s" value={c.status} />], ['Contact person', c.contactPerson], ['Email', c.email],
              ['Phone', c.phone], ['Address', c.address], ['Client since', formatDate(c.createdAt)]].map(([label, value]) => (
              <div key={label}><dt className="text-xs font-medium text-slate-500 uppercase">{label}</dt><dd className="mt-1 text-sm">{value || '—'}</dd></div>
            ))}
            {isStaff && (
              <div className="sm:col-span-2 lg:col-span-3">
                <dt className="text-xs font-medium text-slate-500 uppercase">Internal notes</dt>
                <dd className="mt-1 text-sm whitespace-pre-wrap">{c.notes || '—'}</dd>
              </div>
            )}
          </dl>
          <div className="mt-6 flex gap-1 border-b border-slate-200">
            {tabs.map((t) => (
              <button key={t} type="button" aria-pressed={tab === t} onClick={() => setTab(t)}
                className={`border-b-2 px-4 py-2 text-sm font-medium ${tab === t ? 'border-indigo-600 text-indigo-700' : 'border-transparent text-slate-500'}`}>{t}</button>
            ))}
          </div>
          <div className="card mt-4">
            {tab === 'Projects' && <RelatedList key="p" url="/projects" clientId={id}>{(rows) => <DataTable columns={projectColumns} rows={rows} />}</RelatedList>}
            {tab === 'Tasks' && <RelatedList key="t" url="/tasks" clientId={id}>{(rows) => <TaskTable tasks={rows} />}</RelatedList>}
            {tab === 'Meetings' && <RelatedList key="m" url="/meetings" clientId={id}>{(rows) => <MeetingTable meetings={rows} />}</RelatedList>}
            {tab === 'History' && <QueryView query={history}>{(rows) => <ActivityList activities={rows} />}</QueryView>}
          </div>
          {editing && <ClientForm client={c} onClose={() => setEditing(false)} />}
          {confirm && (
            <ConfirmDialog title="Delete client"
              message={`Delete "${c.companyName}" together with its projects, tasks, meetings, history and portal accounts? This cannot be undone.`}
              loading={remove.isPending} onConfirm={() => remove.mutate()} onClose={() => setConfirm(false)} />
          )}
        </>
      )}
    </QueryView>
  );
}
