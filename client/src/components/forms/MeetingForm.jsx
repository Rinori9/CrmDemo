import { z } from 'zod';
import { FormDialog } from './FormDialog';
import { nullIfEmpty, optional, required } from './schemas';
import { Field, Options } from '../ui';
import { post, put } from '../../api/client';
import { useApi } from '../../api/hooks';
import { MEETING_STATUS, toLocalInput } from '../../lib/format';

const schema = z.object({
  title: required('Title'),
  clientId: z.string().min(1, 'Select a client'),
  projectId: z.string(),
  startsAt: z.string().min(1, 'Date and time are required'),
  durationMinutes: z.coerce.number().int().min(15, 'At least 15 minutes').max(480, 'At most 8 hours'),
  status: z.enum(MEETING_STATUS),
  description: optional(4000),
});

export default function MeetingForm({ meeting, project, onClose }) {
  const clients = useApi('/clients/lookup');
  const projects = useApi('/projects/lookup');
  const defaults = {
    title: meeting?.title ?? '', clientId: meeting?.clientId ?? project?.clientId ?? '',
    projectId: meeting?.projectId ?? project?.id ?? '', startsAt: meeting ? toLocalInput(meeting.startsAt) : '',
    durationMinutes: meeting?.durationMinutes ?? 60, status: meeting?.status ?? 'Scheduled',
    description: meeting?.description ?? '',
  };
  return (
    <FormDialog title={meeting ? 'Edit meeting' : 'Schedule meeting'} schema={schema} defaults={defaults}
      lookups={[clients, projects]} onClose={onClose}
      save={(v) => {
        const body = { ...v, projectId: nullIfEmpty(v.projectId), description: nullIfEmpty(v.description), startsAt: new Date(v.startsAt).toISOString() };
        return meeting ? put(`/meetings/${meeting.id}`, body) : post('/meetings', body);
      }}
      success={meeting ? 'Meeting updated' : 'Meeting scheduled'}>
      {({ register, watch, setValue, formState: { errors } }) => {
        const clientId = watch('clientId');
        return (
          <>
            <Field label="Title" error={errors.title} className="sm:col-span-2"><input className="input" {...register('title')} /></Field>
            <Field label="Client" error={errors.clientId}>
              <select className="input" {...register('clientId', { onChange: () => setValue('projectId', '') })}>
                <Options values={clients.data ?? []} placeholder="Select…" />
              </select>
            </Field>
            <Field label="Project">
              <select className="input" {...register('projectId')}>
                <Options values={(projects.data ?? []).filter((p) => p.clientId === clientId)} placeholder="No project" />
              </select>
            </Field>
            <Field label="Date and time" error={errors.startsAt}><input type="datetime-local" className="input" {...register('startsAt')} /></Field>
            <Field label="Duration (minutes)" error={errors.durationMinutes}><input type="number" min="15" max="480" step="15" className="input" {...register('durationMinutes')} /></Field>
            <Field label="Status" className="sm:col-span-2"><select className="input" {...register('status')}><Options values={MEETING_STATUS} /></select></Field>
            <Field label="Description" error={errors.description} className="sm:col-span-2"><textarea rows={3} className="input" {...register('description')} /></Field>
          </>
        );
      }}
    </FormDialog>
  );
}
