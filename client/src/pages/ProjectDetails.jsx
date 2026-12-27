import { useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import { Pencil, Plus, Trash2 } from 'lucide-react';
import MeetingTable from '../components/MeetingTable';
import TaskTable from '../components/TaskTable';
import MeetingForm from '../components/forms/MeetingForm';
import ProjectForm from '../components/forms/ProjectForm';
import TaskForm from '../components/forms/TaskForm';
import { Badge, Button, ConfirmDialog, PageHeader, Pagination, Progress, QueryView } from '../components/ui';
import { useAuth } from '../auth/AuthContext';
import { useAction, useApi, useRecord } from '../api/hooks';
import { del } from '../api/client';
import { formatDate } from '../lib/format';
import { useListParams } from './useListParams';

function Section({ title, url, projectId, action, children }) {
  const [params, , setPage] = useListParams({ projectId });
  const query = useApi(url, params);
  return (
    <section className="card mt-6">
      <div className="flex items-center justify-between px-5 py-3"><h2 className="font-semibold">{title}</h2>{action}</div>
      <QueryView query={query}>{(data) => (<>{children(data.items)}<Pagination data={data} onPage={setPage} /></>)}</QueryView>
    </section>
  );
}

export default function ProjectDetails() {
  const { id } = useParams();
  return <ProjectView key={id} id={id} />;
}

function ProjectView({ id }) {
  const { isStaff } = useAuth();
  const navigate = useNavigate();
  const [dialog, setDialog] = useState(null);
  const query = useRecord(`/projects/${id}`);
  const remove = useAction(() => del(`/projects/${id}`), { success: 'Project deleted', onSuccess: () => navigate('/projects', { replace: true }) });
  const close = () => setDialog(null);

  if (remove.isSuccess) return null;

  return (
    <QueryView query={query}>
      {(p) => (
        <>
          <PageHeader title={p.name} subtitle={<Link className="link" to={`/clients/${p.clientId}`}>{p.clientName}</Link>}>
            {isStaff && <Button variant="secondary" icon={Pencil} onClick={() => setDialog('edit')}>Edit</Button>}
            {isStaff && <Button variant="danger" icon={Trash2} onClick={() => setDialog('delete')}>Delete</Button>}
          </PageHeader>
          <div className="card p-5">
            <dl className="grid gap-4 sm:grid-cols-3 lg:grid-cols-5">
              {[['Status', <Badge key="s" value={p.status} />], ['Progress', <Progress key="p" value={p.progress} />],
                ['Manager', p.managerName], ['Start date', formatDate(p.startDate)], ['Deadline', formatDate(p.deadline)]].map(([label, value]) => (
                <div key={label}><dt className="text-xs font-medium text-slate-500 uppercase">{label}</dt><dd className="mt-1 text-sm">{value}</dd></div>
              ))}
            </dl>
            <p className="mt-5 text-sm whitespace-pre-wrap text-slate-600">{p.description || 'No description.'}</p>
          </div>
          <Section title="Tasks" url="/tasks" projectId={id}
            action={isStaff && <Button variant="secondary" icon={Plus} onClick={() => setDialog('task')}>Add task</Button>}>
            {(rows) => <TaskTable tasks={rows} />}
          </Section>
          <Section title="Meetings" url="/meetings" projectId={id}
            action={isStaff && <Button variant="secondary" icon={Plus} onClick={() => setDialog('meeting')}>Schedule meeting</Button>}>
            {(rows) => <MeetingTable meetings={rows} />}
          </Section>
          {dialog === 'edit' && <ProjectForm project={p} onClose={close} />}
          {dialog === 'task' && <TaskForm project={p} onClose={close} />}
          {dialog === 'meeting' && <MeetingForm project={p} onClose={close} />}
          {dialog === 'delete' && (
            <ConfirmDialog title="Delete project" message={`Delete "${p.name}" and its tasks? Its meetings are kept but unlinked.`}
              loading={remove.isPending} onConfirm={() => remove.mutate()} onClose={close} />
          )}
        </>
      )}
    </QueryView>
  );
}
