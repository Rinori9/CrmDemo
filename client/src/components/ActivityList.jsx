import { Link } from 'react-router-dom';
import { Empty } from './ui';
import { formatDateTime, humanize } from '../lib/format';

export default function ActivityList({ activities, showClient }) {
  if (!activities.length) return <Empty title="No activity yet" />;
  return (
    <ol className="divide-y divide-slate-100">
      {activities.map((a) => (
        <li key={a.id} className="flex gap-3 px-5 py-3">
          <span className="mt-1.5 size-2 shrink-0 rounded-full bg-indigo-500" aria-hidden="true" />
          <div>
            <p className="text-sm">{a.description}</p>
            <p className="text-xs text-slate-500">
              {humanize(a.type)} · {a.userName} · {formatDateTime(a.occurredAt)}
              {showClient && <> · <Link className="link" to={`/clients/${a.clientId}`}>{a.clientName}</Link></>}
            </p>
          </div>
        </li>
      ))}
    </ol>
  );
}
