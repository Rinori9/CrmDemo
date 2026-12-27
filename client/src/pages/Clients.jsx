import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Pencil, Plus, Trash2 } from 'lucide-react';
import ClientForm from '../components/forms/ClientForm';
import { Badge, Button, ConfirmDialog, DataTable, Filter, IconButton, PageHeader, Pagination, QueryView, SearchInput } from '../components/ui';
import { useAction, useApi } from '../api/hooks';
import { del } from '../api/client';
import { CLIENT_STATUS } from '../lib/format';
import { useListParams } from './useListParams';

export default function Clients() {
  const [params, set, setPage] = useListParams({ search: '', status: '', category: '' });
  const [editing, setEditing] = useState(undefined); // undefined = closed, null = new
  const [deleting, setDeleting] = useState(null);
  const query = useApi('/clients', params);
  const categories = useApi('/clients/categories');
  const remove = useAction((id) => del(`/clients/${id}`), { success: 'Client deleted', onSuccess: () => setDeleting(null) });

  const columns = [
    { header: 'Company', render: (c) => (<><Link className="link" to={`/clients/${c.id}`}>{c.companyName}</Link><p className="text-xs text-slate-500">{c.businessCategory}</p></>) },
    { header: 'Contact', render: (c) => (<>{c.contactPerson}<p className="text-xs text-slate-500">{c.email}</p></>) },
    { header: 'Phone', render: (c) => c.phone ?? '—' },
    { header: 'Status', render: (c) => <Badge value={c.status} /> },
    {
      header: 'Actions',
      render: (c) => (
        <div className="flex gap-1">
          <IconButton icon={Pencil} label={`Edit ${c.companyName}`} onClick={() => setEditing(c)} />
          <IconButton icon={Trash2} label={`Delete ${c.companyName}`} onClick={() => setDeleting(c)} />
        </div>
      ),
    },
  ];

  return (
    <>
      <PageHeader title="Clients" subtitle="Companies and contacts you work with.">
        <Button icon={Plus} onClick={() => setEditing(null)}>New client</Button>
      </PageHeader>
      <div className="card">
        <div className="flex flex-wrap gap-3 p-4">
          <SearchInput placeholder="Search company, contact or email" onSearch={(v) => set('search', v)} />
          <Filter label="All statuses" values={CLIENT_STATUS} value={params.status} onChange={(v) => set('status', v)} />
          <Filter label="All categories" values={categories.data ?? []} value={params.category} onChange={(v) => set('category', v)} />
        </div>
        <QueryView query={query}>
          {(data) => (<><DataTable columns={columns} rows={data.items} /><Pagination data={data} onPage={setPage} /></>)}
        </QueryView>
      </div>
      {editing !== undefined && <ClientForm client={editing} onClose={() => setEditing(undefined)} />}
      {deleting && (
        <ConfirmDialog title="Delete client"
          message={`Delete "${deleting.companyName}" together with its projects, tasks, meetings, history and portal accounts? This cannot be undone.`}
          loading={remove.isPending} onConfirm={() => remove.mutate(deleting.id)} onClose={() => setDeleting(null)} />
      )}
    </>
  );
}
