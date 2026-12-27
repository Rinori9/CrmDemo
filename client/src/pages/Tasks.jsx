import { useState } from 'react';
import { Plus } from 'lucide-react';
import TaskTable from '../components/TaskTable';
import TaskForm from '../components/forms/TaskForm';
import { Button, Filter, PageHeader, Pagination, QueryView, SearchInput } from '../components/ui';
import { useAuth } from '../auth/AuthContext';
import { useApi } from '../api/hooks';
import { PRIORITY, TASK_STATUS } from '../lib/format';
import { useListParams } from './useListParams';

export default function Tasks() {
  const { user, isStaff } = useAuth();
  const [params, set, setPage] = useListParams({ search: '', status: '', priority: '', assigneeId: '' });
  const [creating, setCreating] = useState(false);
  const query = useApi('/tasks', params);
  return (
    <>
      <PageHeader title="Tasks" subtitle="Work items, owners and due dates.">
        {isStaff && <Button icon={Plus} onClick={() => setCreating(true)}>New task</Button>}
      </PageHeader>
      <div className="card">
        <div className="flex flex-wrap items-center gap-3 p-4">
          <SearchInput placeholder="Search tasks" onSearch={(v) => set('search', v)} />
          <Filter label="All statuses" values={TASK_STATUS} value={params.status} onChange={(v) => set('status', v)} />
          <Filter label="All priorities" values={PRIORITY} value={params.priority} onChange={(v) => set('priority', v)} />
          {isStaff && (
            <label className="flex items-center gap-2 text-sm">
              <input type="checkbox" checked={params.assigneeId === user.id} onChange={(e) => set('assigneeId', e.target.checked ? user.id : '')} />
              Assigned to me
            </label>
          )}
        </div>
        <QueryView query={query}>
          {(data) => (<><TaskTable tasks={data.items} /><Pagination data={data} onPage={setPage} /></>)}
        </QueryView>
      </div>
      {creating && <TaskForm onClose={() => setCreating(false)} />}
    </>
  );
}
