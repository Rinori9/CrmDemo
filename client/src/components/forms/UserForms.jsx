import { z } from 'zod';
import { FormDialog } from './FormDialog';
import { email, password, required } from './schemas';
import { Field, Options } from '../ui';
import { post, put } from '../../api/client';
import { useApi } from '../../api/hooks';
import { ROLES } from '../../lib/format';

const base = {
  fullName: required('Full name', 150),
  email,
  role: z.enum(ROLES),
  clientId: z.string(),
  isActive: z.boolean(),
};
const needsCompany = [(v) => v.role !== 'Client' || v.clientId !== '', { path: ['clientId'], message: 'Select the company' }];
const createSchema = z.object({ ...base, password }).refine(...needsCompany);
const editSchema = z.object(base).refine(...needsCompany);

export function UserForm({ user, onClose }) {
  const clients = useApi('/clients/lookup');
  const defaults = {
    fullName: user?.fullName ?? '', email: user?.email ?? '', role: user?.role ?? 'Manager',
    clientId: user?.clientId ?? '', isActive: user?.isActive ?? true, ...(user ? {} : { password: '' }),
  };
  
  const roles = !user ? ROLES : user.role === 'Client' ? ['Client'] : ['SuperAdmin', 'Manager'];

  return (
    <FormDialog title={user ? 'Edit user' : 'New user'} schema={user ? editSchema : createSchema} defaults={defaults}
      lookups={[clients]} onClose={onClose}
      save={(v) => {
        const body = { ...v, clientId: v.role === 'Client' ? v.clientId : null };
        return user ? put(`/users/${user.id}`, body) : post('/users', body);
      }}
      success={user ? 'User updated' : 'User created'}>
      {({ register, watch, formState: { errors } }) => (
        <>
          <Field label="Full name" error={errors.fullName}><input className="input" {...register('fullName')} /></Field>
          <Field label="Email" error={errors.email}><input type="email" className="input" {...register('email')} /></Field>
          <Field label="Role"><select className="input" {...register('role')}><Options values={roles} /></select></Field>
          {watch('role') === 'Client' && (
            <Field label="Client company" error={errors.clientId}>
              <select className="input" {...register('clientId')}><Options values={clients.data ?? []} placeholder="Select…" /></select>
            </Field>
          )}
          {!user && (
            <Field label="Initial password" error={errors.password} className="sm:col-span-2">
              <input type="password" autoComplete="new-password" className="input" {...register('password')} />
            </Field>
          )}
          {user && (
            <label className="flex items-center gap-2 text-sm sm:col-span-2">
              <input type="checkbox" className="size-4" {...register('isActive')} /> Account is active
            </label>
          )}
        </>
      )}
    </FormDialog>
  );
}

export function PasswordForm({ user, onClose }) {
  return (
    <FormDialog title={`Reset password — ${user.fullName}`} schema={z.object({ password })} defaults={{ password: '' }}
      onClose={onClose} save={(v) => put(`/users/${user.id}/password`, v)} success="Password changed">
      {({ register, formState: { errors } }) => (
        <Field label="New password" error={errors.password} className="sm:col-span-2">
          <input type="password" autoComplete="new-password" className="input" {...register('password')} />
        </Field>
      )}
    </FormDialog>
  );
}
