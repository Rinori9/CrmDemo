import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Pencil, Trash2 } from 'lucide-react';
import { Badge, ConfirmDialog, DataTable, IconButton, Options } from './ui';
import TaskForm from './forms/TaskForm';
import { useAuth } from '../auth/AuthContext';
import { useAction } from '../api/hooks';
import { del, patch } from '../api/client';
import { formatDate, TASK_STATUS, todayIso } from '../lib/format';


export default function TaskTable({ tasks, emptyHint }) {
  const { isStaff } = useAuth();
  const [editing, setEditing] = useState(null);
  const [deleting, setDeleting] = useState(null);
  const setStatus = useAction(({ id, status }) => patch(`/tasks/${id}/status`, { status }), { success: 'Task status updated' });
  const remove = useAction((id) => del(`/tasks/${id}`), { success: 'Task deleted', onSuccess: () => setDeleting(null) });
  const today = todayIso();

  const columns = [
    { header: 'Task', render: (t) => (<><p className="font-medium">{t.title}</p><p className="max-w-xs truncate text-xs text-slate-500">{t.description}</p></>) },
    {
      header: 'Project / client',
      render: (t) => (
        <>
          {t.projectId ? <Link className="link" to={`/projects/${t.projectId}`}>{t.projectName}</Link> : <span>Internal</span>}
          <p className="text-xs text-slate-500">{t.clientName}</p>
        </>
      ),
    },
    { header: 'Assignee', render: (t) => t.assigneeName },
    { header: 'Priority', render: (t) => <Badge value={t.priority} /> },
    {
      header: 'Due',
      render: (t) => <span className={t.status !== 'Done' && t.dueDate && t.dueDate < today ? 'font-medium text-red-600' : ''}>{formatDate(t.dueDate)}</span>,
    },
    {
      header: 'Status',
      render: (t) => (isStaff ? (
        <select className="input w-32 py-1" aria-label={`Status of ${t.title}`} value={t.status} disabled={setStatus.isPending}
          onChange={(e) => setStatus.mutate({ id: t.id, status: e.target.value })}>
          <Options values={TASK_STATUS} />
        </select>
      ) : <Badge value={t.status} />),
    },
  ];
  if (isStaff) {
    columns.push({
      header: 'Actions',
      render: (t) => (
        <div className="flex gap-1">
          <IconButton icon={Pencil} label={`Edit ${t.title}`} onClick={() => setEditing(t)} />
          <IconButton icon={Trash2} label={`Delete ${t.title}`} onClick={() => setDeleting(t)} />
        </div>
      ),
    });
  }

  return (
    <>
      <DataTable columns={columns} rows={tasks} emptyHint={emptyHint} />
      {editing && <TaskForm task={editing} onClose={() => setEditing(null)} />}
      {deleting && (
        <ConfirmDialog title="Delete task" message={`Delete "${deleting.title}"? This cannot be undone.`}
          loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(null)} />
      )}
    </>
  );
}
