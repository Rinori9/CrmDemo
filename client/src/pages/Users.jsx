import { useState } from 'react';
import { KeyRound, Pencil, Plus } from 'lucide-react';
import { PasswordForm, UserForm } from '../components/forms/UserForms';
import { Badge, Button, DataTable, IconButton, PageHeader, Pagination, QueryView, SearchInput } from '../components/ui';
import { useApi } from '../api/hooks';
import { useListParams } from './useListParams';

export default function Users() {
  const [params, set, setPage] = useListParams({ search: '' });
  const [editing, setEditing] = useState(undefined);
  const [resetting, setResetting] = useState(null);
  const query = useApi('/users', params);
  const columns = [
    { header: 'Name', render: (u) => (<><p className="font-medium">{u.fullName}</p><p className="text-xs text-slate-500">{u.email}</p></>) },
    { header: 'Role', render: (u) => <Badge value={u.role} tone="blue" /> },
    { header: 'Company', render: (u) => u.clientName ?? '—' },
    { header: 'Status', render: (u) => <Badge value={u.isActive ? 'Active' : 'Inactive'} /> },
    {
      header: 'Actions',
      render: (u) => (
        <div className="flex gap-1">
          <IconButton icon={Pencil} label={`Edit ${u.fullName}`} onClick={() => setEditing(u)} />
          <IconButton icon={KeyRound} label={`Reset password for ${u.fullName}`} onClick={() => setResetting(u)} />
        </div>
      ),
    },
  ];
  return (
    <>
      <PageHeader title="User management" subtitle="Accounts and roles. Deactivate accounts to remove access.">
        <Button icon={Plus} onClick={() => setEditing(null)}>New user</Button>
      </PageHeader>
      <div className="card">
        <div className="flex p-4"><SearchInput placeholder="Search name or email" onSearch={(v) => set('search', v)} /></div>
        <QueryView query={query}>
          {(data) => (<><DataTable columns={columns} rows={data.items} /><Pagination data={data} onPage={setPage} /></>)}
        </QueryView>
      </div>
      {editing !== undefined && <UserForm user={editing} onClose={() => setEditing(undefined)} />}
      {resetting && <PasswordForm user={resetting} onClose={() => setResetting(null)} />}
    </>
  );
}
