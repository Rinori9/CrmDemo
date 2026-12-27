import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Pencil, Trash2 } from 'lucide-react';
import { Badge, ConfirmDialog, DataTable, IconButton } from './ui';
import MeetingForm from './forms/MeetingForm';
import { useAuth } from '../auth/AuthContext';
import { useAction } from '../api/hooks';
import { del } from '../api/client';
import { formatDateTime } from '../lib/format';

export default function MeetingTable({ meetings, emptyHint }) {
  const { isStaff } = useAuth();
  const [editing, setEditing] = useState(null);
  const [deleting, setDeleting] = useState(null);
  const remove = useAction((id) => del(`/meetings/${id}`), { success: 'Meeting deleted', onSuccess: () => setDeleting(null) });

  const columns = [
    { header: 'Meeting', render: (m) => (<><p className="font-medium">{m.title}</p><p className="max-w-xs truncate text-xs text-slate-500">{m.description}</p></>) },
    { header: 'When', render: (m) => (<>{formatDateTime(m.startsAt)}<p className="text-xs text-slate-500">{m.durationMinutes} min</p></>) },
    { header: 'Client', render: (m) => <Link className="link" to={`/clients/${m.clientId}`}>{m.clientName}</Link> },
    { header: 'Project', render: (m) => (m.projectId ? <Link className="link" to={`/projects/${m.projectId}`}>{m.projectName}</Link> : '—') },
    { header: 'Status', render: (m) => <Badge value={m.status} /> },
  ];
  if (isStaff) {
    columns.push({
      header: 'Actions',
      render: (m) => (
        <div className="flex gap-1">
          <IconButton icon={Pencil} label={`Edit ${m.title}`} onClick={() => setEditing(m)} />
          <IconButton icon={Trash2} label={`Delete ${m.title}`} onClick={() => setDeleting(m)} />
        </div>
      ),
    });
  }

  return (
    <>
      <DataTable columns={columns} rows={meetings} emptyHint={emptyHint} />
      {editing && <MeetingForm meeting={editing} onClose={() => setEditing(null)} />}
      {deleting && (
        <ConfirmDialog title="Delete meeting" message={`Delete "${deleting.title}"? This cannot be undone.`}
          loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(null)} />
      )}
    </>
  );
}
