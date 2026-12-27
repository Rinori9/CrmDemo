import { useState } from 'react';
import { Plus } from 'lucide-react';
import MeetingTable from '../components/MeetingTable';
import MeetingForm from '../components/forms/MeetingForm';
import { Button, Filter, PageHeader, Pagination, QueryView, SearchInput } from '../components/ui';
import { useAuth } from '../auth/AuthContext';
import { useApi } from '../api/hooks';
import { MEETING_STATUS } from '../lib/format';
import { useListParams } from './useListParams';

export default function Meetings() {
  const { isStaff } = useAuth();
  const [params, set, setPage] = useListParams({ search: '', status: '', upcoming: false });
  const [creating, setCreating] = useState(false);
  const query = useApi('/meetings', params);
  return (
    <>
      <PageHeader title="Meetings" subtitle="Client meetings and follow-ups.">
        {isStaff && <Button icon={Plus} onClick={() => setCreating(true)}>Schedule meeting</Button>}
      </PageHeader>
      <div className="card">
        <div className="flex flex-wrap items-center gap-3 p-4">
          <SearchInput placeholder="Search title or client" onSearch={(v) => set('search', v)} />
          <Filter label="All statuses" values={MEETING_STATUS} value={params.status} onChange={(v) => set('status', v)} />
          <label className="flex items-center gap-2 text-sm">
            <input type="checkbox" checked={params.upcoming} onChange={(e) => set('upcoming', e.target.checked)} /> Upcoming only
          </label>
        </div>
        <QueryView query={query}>
          {(data) => (<><MeetingTable meetings={data.items} /><Pagination data={data} onPage={setPage} /></>)}
        </QueryView>
      </div>
      {creating && <MeetingForm onClose={() => setCreating(false)} />}
    </>
  );
}
