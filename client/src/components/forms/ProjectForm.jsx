import { z } from 'zod';
import { FormDialog } from './FormDialog';
import { nullIfEmpty, optional, required } from './schemas';
import { Field, Options } from '../ui';
import { post, put } from '../../api/client';
import { useApi } from '../../api/hooks';
import { PROJECT_STATUS, todayIso } from '../../lib/format';

const schema = z.object({
  name: required('Name'),
  clientId: z.string().min(1, 'Select a client'),
  managerId: z.string().min(1, 'Select a manager'),
  startDate: z.string().min(1, 'Start date is required'),
  deadline: z.string().min(1, 'Deadline is required'),
  status: z.enum(PROJECT_STATUS),
  progress: z.coerce.number().int('Whole numbers only').min(0, 'Minimum 0').max(100, 'Maximum 100'),
  description: optional(4000),
}).refine((v) => v.deadline >= v.startDate, { path: ['deadline'], message: 'Deadline cannot be before the start date' });

export default function ProjectForm({ project, onClose }) {
  const clients = useApi('/clients/lookup');
  const staff = useApi('/users/assignable');
  const managers = (staff.data ?? []).slice();
 
  if (project && !managers.some((m) => m.id === project.managerId)) managers.push({ id: project.managerId, name: project.managerName });

  const defaults = {
    name: project?.name ?? '', clientId: project?.clientId ?? '', managerId: project?.managerId ?? '',
    startDate: project?.startDate ?? todayIso(), deadline: project?.deadline ?? '',
    status: project?.status ?? 'Planning', progress: project?.progress ?? 0, description: project?.description ?? '',
  };
  return (
    <FormDialog title={project ? 'Edit project' : 'New project'} schema={schema} defaults={defaults}
      lookups={[clients, staff]} onClose={onClose}
      save={(v) => {
        const body = { ...v, description: nullIfEmpty(v.description) };
        return project ? put(`/projects/${project.id}`, body) : post('/projects', body);
      }}
      success={project ? 'Project updated' : 'Project created'}>
      {({ register, formState: { errors } }) => (
        <>
          <Field label="Project name" error={errors.name} className="sm:col-span-2"><input className="input" {...register('name')} /></Field>
          <Field label="Client" error={errors.clientId}>
            { }
            <select className={`input ${project ? 'pointer-events-none bg-slate-100' : ''}`} tabIndex={project ? -1 : 0} {...register('clientId')}>
              <Options values={clients.data ?? []} placeholder="Select…" />
            </select>
          </Field>
          <Field label="Responsible manager" error={errors.managerId}>
            <select className="input" {...register('managerId')}><Options values={managers} placeholder="Select…" /></select>
          </Field>
          <Field label="Start date" error={errors.startDate}><input type="date" className="input" {...register('startDate')} /></Field>
          <Field label="Deadline" error={errors.deadline}><input type="date" className="input" {...register('deadline')} /></Field>
          <Field label="Status"><select className="input" {...register('status')}><Options values={PROJECT_STATUS} /></select></Field>
          <Field label="Progress (%)" error={errors.progress}><input type="number" min="0" max="100" className="input" {...register('progress')} /></Field>
          <Field label="Description" error={errors.description} className="sm:col-span-2"><textarea rows={3} className="input" {...register('description')} /></Field>
        </>
      )}
    </FormDialog>
  );
}
