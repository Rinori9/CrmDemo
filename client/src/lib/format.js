export const humanize = (value) => (value ? value.replace(/([a-z])([A-Z])/g, '$1 $2') : '');

// "YYYY-MM-DD" values are calendar dates: parse them as local so they never shift by a day.
export function formatDate(value) {
  if (!value) return '—';
  const [y, m, d] = value.slice(0, 10).split('-').map(Number);
  return new Date(y, m - 1, d).toLocaleDateString('en-GB', { day: '2-digit', month: 'short', year: 'numeric' });
}

export const formatDateTime = (value) =>
  new Date(value).toLocaleString('en-GB', { day: '2-digit', month: 'short', year: 'numeric', hour: '2-digit', minute: '2-digit' });

const pad = (n) => String(n).padStart(2, '0');
export const toLocalInput = (value) => {
  const d = new Date(value);
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}`;
};
export const todayIso = () => toLocalInput(new Date()).slice(0, 10);

export const CLIENT_STATUS = ['Lead', 'Active', 'Inactive'];
export const PROJECT_STATUS = ['Planning', 'InProgress', 'OnHold', 'Completed', 'Cancelled'];
export const TASK_STATUS = ['Todo', 'InProgress', 'Review', 'Done'];
export const PRIORITY = ['Low', 'Medium', 'High', 'Critical'];
export const MEETING_STATUS = ['Scheduled', 'Completed', 'Cancelled'];
export const ROLES = ['SuperAdmin', 'Manager', 'Client'];
