import { useEffect, useId, useRef, useState, cloneElement } from 'react';
import { AlertTriangle, ChevronLeft, ChevronRight, Inbox, Loader2, Search, X } from 'lucide-react';
import { errorMessage } from '../../api/client';
import { humanize } from '../../lib/format';

const variants = {
  primary: 'bg-indigo-600 text-white hover:bg-indigo-700',
  secondary: 'border border-slate-300 bg-white text-slate-700 hover:bg-slate-50',
  danger: 'bg-red-600 text-white hover:bg-red-700',
  ghost: 'text-slate-500 hover:bg-slate-100 hover:text-slate-800',
};

export function Button({ variant = 'primary', loading, icon: Icon, children, className = '', ...props }) {
  return (
    <button type="button" {...props} disabled={props.disabled || loading}
      className={`inline-flex items-center justify-center gap-2 rounded-lg px-3.5 py-2 text-sm font-medium transition disabled:opacity-60 ${variants[variant]} ${className}`}>
      {loading ? <Loader2 className="size-4 animate-spin" /> : Icon && <Icon className="size-4" />}
      {children}
    </button>
  );
}

export const IconButton = ({ icon: Icon, label, ...props }) => (
  <button type="button" {...props} aria-label={label} title={label}
    className="rounded-md p-1.5 text-slate-500 hover:bg-slate-100 hover:text-slate-900">
    <Icon className="size-4" />
  </button>
);

export function Field({ label, error, children, className = '' }) {
  const id = useId();
  return (
    <div className={className}>
      <label htmlFor={id} className="mb-1 block text-sm font-medium text-slate-700">{label}</label>
      {cloneElement(children, { id, 'aria-invalid': Boolean(error) })}
      {error && <p className="mt-1 text-xs text-red-600">{error.message}</p>}
    </div>
  );
}

export const Options = ({ values, placeholder }) => (
  <>
    {placeholder !== undefined && <option value="">{placeholder}</option>}
    {values.map((v) => (typeof v === 'string'
      ? <option key={v} value={v}>{humanize(v)}</option>
      : <option key={v.id} value={v.id}>{v.name}</option>))}
  </>
);

const tones = {
  green: 'bg-emerald-50 text-emerald-700 ring-emerald-200',
  blue: 'bg-blue-50 text-blue-700 ring-blue-200',
  amber: 'bg-amber-50 text-amber-800 ring-amber-200',
  red: 'bg-red-50 text-red-700 ring-red-200',
  gray: 'bg-slate-100 text-slate-600 ring-slate-200',
};
const statusTone = {
  Active: 'green', Completed: 'green', Done: 'green',
  InProgress: 'blue', Scheduled: 'blue', Lead: 'blue',
  OnHold: 'amber', Review: 'amber', High: 'amber',
  Critical: 'red', Cancelled: 'red',
};
export const Badge = ({ value, tone }) => (
  <span className={`inline-block rounded-full px-2.5 py-0.5 text-xs font-medium whitespace-nowrap ring-1 ${tones[tone ?? statusTone[value] ?? 'gray']}`}>
    {humanize(value)}
  </span>
);

export const Progress = ({ value }) => (
  <div className="flex items-center gap-2">
    <div className="h-2 w-28 overflow-hidden rounded-full bg-slate-200" role="progressbar" aria-valuenow={value} aria-valuemin={0} aria-valuemax={100}>
      <div className="h-full rounded-full bg-indigo-600" style={{ width: `${value}%` }} />
    </div>
    <span className="text-xs text-slate-500">{value}%</span>
  </div>
);

export const PageHeader = ({ title, subtitle, children }) => (
  <div className="mb-6 flex flex-wrap items-end justify-between gap-3">
    <div>
      <h1 className="text-2xl font-semibold tracking-tight text-slate-900">{title}</h1>
      {subtitle && <p className="mt-1 text-sm text-slate-500">{subtitle}</p>}
    </div>
    <div className="flex flex-wrap gap-2">{children}</div>
  </div>
);

export const Spinner = ({ label = 'Loading…' }) => (
  <div className="flex items-center justify-center gap-2 p-10 text-sm text-slate-500" role="status">
    <Loader2 className="size-5 animate-spin" /> {label}
  </div>
);

export const Empty = ({ title = 'Nothing here yet', hint }) => (
  <div className="p-10 text-center">
    <Inbox className="mx-auto size-8 text-slate-300" />
    <p className="mt-2 text-sm font-medium text-slate-700">{title}</p>
    {hint && <p className="mt-1 text-sm text-slate-500">{hint}</p>}
  </div>
);

export const ErrorState = ({ error, onRetry }) => (
  <div className="p-10 text-center" role="alert">
    <AlertTriangle className="mx-auto size-8 text-amber-500" />
    <p className="mt-2 text-sm text-slate-700">{errorMessage(error)}</p>
    {onRetry && <Button variant="secondary" className="mt-3" onClick={() => onRetry()}>Try again</Button>}
  </div>
);

/** Renders loading and error states; children receive data only once it exists. */
export function QueryView({ query, children }) {
  if (query.isPending) return <Spinner />;
  if (query.isError) return <ErrorState error={query.error} onRetry={query.refetch} />;
  return children(query.data);
}

export function DataTable({ columns, rows, emptyHint }) {
  if (!rows.length) return <Empty title="No records found" hint={emptyHint} />;
  return (
    <div className="overflow-x-auto">
      <table className="min-w-full divide-y divide-slate-200">
        <thead className="bg-slate-50">
          <tr>{columns.map((c) => <th key={c.header} scope="col" className="th">{c.header}</th>)}</tr>
        </thead>
        <tbody className="divide-y divide-slate-100">
          {rows.map((row) => (
            <tr key={row.id} className="hover:bg-slate-50/60">
              {columns.map((c) => <td key={c.header} className="td">{c.render(row)}</td>)}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export function Pagination({ data, onPage }) {
  const pages = Math.max(1, Math.ceil(data.total / data.pageSize));
  // After deleting the last row of a page, step back instead of showing an empty page.
  useEffect(() => { if (data.page > pages) onPage(pages); }, [data.page, pages, onPage]);
  if (!data.total) return null;
  return (
    <div className="flex items-center justify-between border-t border-slate-200 px-4 py-3 text-sm text-slate-500">
      <span>{data.total} record{data.total === 1 ? '' : 's'} · page {data.page} of {pages}</span>
      <div className="flex gap-1">
        <Button variant="secondary" icon={ChevronLeft} aria-label="Previous page" disabled={data.page <= 1} onClick={() => onPage(data.page - 1)} />
        <Button variant="secondary" icon={ChevronRight} aria-label="Next page" disabled={data.page >= pages} onClick={() => onPage(data.page + 1)} />
      </div>
    </div>
  );
}

export function SearchInput({ onSearch, placeholder }) {
  const [value, setValue] = useState('');
  const callback = useRef(onSearch);
  callback.current = onSearch;
  const first = useRef(true);
  useEffect(() => {
    if (first.current) { first.current = false; return undefined; }
    const timer = setTimeout(() => callback.current(value.trim()), 300);
    return () => clearTimeout(timer);
  }, [value]);
  return (
    <div className="relative min-w-52 flex-1">
      <Search className="pointer-events-none absolute top-2.5 left-3 size-4 text-slate-400" />
      <input className="input pl-9" value={value} onChange={(e) => setValue(e.target.value)} placeholder={placeholder} aria-label={placeholder} />
    </div>
  );
}

export const Filter = ({ label, values, value, onChange }) => (
  <select className="input w-auto" aria-label={label} value={value} onChange={(e) => onChange(e.target.value)}>
    <Options values={values} placeholder={label} />
  </select>
);

/** Native <dialog>: focus trapping and Escape handling come from the browser. */
export function Modal({ title, onClose, children }) {
  const ref = useRef(null);
  const titleId = useId();
  useEffect(() => { if (!ref.current.open) ref.current.showModal(); }, []);
  return (
    <dialog ref={ref} aria-labelledby={titleId} onCancel={(e) => { e.preventDefault(); onClose(); }}
      className="m-auto max-h-[90vh] w-[min(36rem,calc(100vw-2rem))] rounded-2xl p-0 shadow-2xl backdrop:bg-slate-900/50">
      <div className="flex items-center justify-between border-b border-slate-200 px-5 py-4">
        <h2 id={titleId} className="text-lg font-semibold">{title}</h2>
        <IconButton icon={X} label="Close" onClick={onClose} />
      </div>
      <div className="p-5">{children}</div>
    </dialog>
  );
}

export function ConfirmDialog({ title, message, confirmLabel = 'Delete', loading, onConfirm, onClose }) {
  return (
    <Modal title={title} onClose={onClose}>
      <p className="text-sm text-slate-600">{message}</p>
      <div className="mt-6 flex justify-end gap-2">
        <Button variant="secondary" onClick={onClose}>Cancel</Button>
        <Button variant="danger" loading={loading} onClick={onConfirm}>{confirmLabel}</Button>
      </div>
    </Modal>
  );
}
