import { z } from 'zod';
import { FormDialog } from './FormDialog';
import { nullIfEmpty, optional, required } from './schemas';
import { Field, Options } from '../ui';
import { post, put } from '../../api/client';
import { useApi } from '../../api/hooks';
import { PRIORITY, TASK_STATUS } from '../../lib/format';

const schema = z.object({
  title: required('Title'),
  clientId: z.string().min(1, 'Select a client'),
  projectId: z.string(),
  assigneeId: z.string().min(1, 'Select who does it'),
  priority: z.enum(PRIORITY),
  status: z.enum(TASK_STATUS),
  dueDate: z.string(),
  description: optional(4000),
});

export default function TaskForm({ task, project, onClose }) {
  const clients = useApi('/clients/lookup');
  const projects = useApi('/projects/lookup');
  const staff = useApi('/users/assignable');
  const assignees = (staff.data ?? []).slice();
  if (task && !assignees.some((a) => a.id === task.assigneeId)) assignees.push({ id: task.assigneeId, name: task.assigneeName });

  const defaults = {
    title: task?.title ?? '', clientId: task?.clientId ?? project?.clientId ?? '',
    projectId: task?.projectId ?? project?.id ?? '', assigneeId: task?.assigneeId ?? '',
    priority: task?.priority ?? 'Medium', status: task?.status ?? 'Todo', dueDate: task?.dueDate ?? '',
    description: task?.description ?? '',
  };
  return (
    <FormDialog title={task ? 'Edit task' : 'New task'} schema={schema} defaults={defaults}
      lookups={[clients, projects, staff]} onClose={onClose}
      save={(v) => {
        const body = { ...v, projectId: nullIfEmpty(v.projectId), dueDate: nullIfEmpty(v.dueDate), description: nullIfEmpty(v.description) };
        return task ? put(`/tasks/${task.id}`, body) : post('/tasks', body);
      }}
      success={task ? 'Task updated' : 'Task created'}>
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
                <Options values={(projects.data ?? []).filter((p) => p.clientId === clientId)} placeholder="No project (internal)" />
              </select>
            </Field>
            <Field label="Assigned to" error={errors.assigneeId}>
              <select className="input" {...register('assigneeId')}><Options values={assignees} placeholder="Select…" /></select>
            </Field>
            <Field label="Due date"><input type="date" className="input" {...register('dueDate')} /></Field>
            <Field label="Priority"><select className="input" {...register('priority')}><Options values={PRIORITY} /></select></Field>
            <Field label="Status"><select className="input" {...register('status')}><Options values={TASK_STATUS} /></select></Field>
            <Field label="Description" error={errors.description} className="sm:col-span-2"><textarea rows={3} className="input" {...register('description')} /></Field>
          </>
        );
      }}
    </FormDialog>
  );
}
