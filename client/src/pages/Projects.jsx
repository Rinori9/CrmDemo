import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Plus } from 'lucide-react';
import ProjectForm from '../components/forms/ProjectForm';
import { Badge, Button, DataTable, Filter, PageHeader, Pagination, Progress, QueryView, SearchInput } from '../components/ui';
import { useAuth } from '../auth/AuthContext';
import { useApi } from '../api/hooks';
import { formatDate, PROJECT_STATUS } from '../lib/format';
import { useListParams } from './useListParams';

const columns = [
  { header: 'Project', render: (p) => (<><Link className="link" to={`/projects/${p.id}`}>{p.name}</Link><p className="text-xs text-slate-500">{p.clientName}</p></>) },
  { header: 'Manager', render: (p) => p.managerName },
  { header: 'Start', render: (p) => formatDate(p.startDate) },
  { header: 'Deadline', render: (p) => formatDate(p.deadline) },
  { header: 'Status', render: (p) => <Badge value={p.status} /> },
  { header: 'Progress', render: (p) => <Progress value={p.progress} /> },
];

export default function Projects() {
  const { isStaff } = useAuth();
  const [params, set, setPage] = useListParams({ search: '', status: '' });
  const [creating, setCreating] = useState(false);
  const query = useApi('/projects', params);
  return (
    <>
      <PageHeader title="Projects" subtitle="Delivery status across client work.">
        {isStaff && <Button icon={Plus} onClick={() => setCreating(true)}>New project</Button>}
      </PageHeader>
      <div className="card">
        <div className="flex flex-wrap gap-3 p-4">
          <SearchInput placeholder="Search project or client" onSearch={(v) => set('search', v)} />
          <Filter label="All statuses" values={PROJECT_STATUS} value={params.status} onChange={(v) => set('status', v)} />
        </div>
        <QueryView query={query}>
          {(data) => (<><DataTable columns={columns} rows={data.items} /><Pagination data={data} onPage={setPage} /></>)}
        </QueryView>
      </div>
      {creating && <ProjectForm onClose={() => setCreating(false)} />}
    </>
  );
}
