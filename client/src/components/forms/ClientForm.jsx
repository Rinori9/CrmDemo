import { z } from 'zod';
import { FormDialog } from './FormDialog';
import { email, optional, required } from './schemas';
import { Field, Options } from '../ui';
import { post, put } from '../../api/client';
import { CLIENT_STATUS } from '../../lib/format';

const schema = z.object({
  companyName: required('Company name'),
  contactPerson: required('Contact person', 150),
  email,
  phone: optional(50),
  address: optional(300),
  businessCategory: optional(100),
  status: z.enum(CLIENT_STATUS),
  notes: optional(4000),
});

export default function ClientForm({ client, onClose }) {
  const defaults = {
    companyName: client?.companyName ?? '', contactPerson: client?.contactPerson ?? '', email: client?.email ?? '',
    phone: client?.phone ?? '', address: client?.address ?? '', businessCategory: client?.businessCategory ?? '',
    status: client?.status ?? 'Lead', notes: client?.notes ?? '',
  };
  return (
    <FormDialog title={client ? 'Edit client' : 'New client'} schema={schema} defaults={defaults} onClose={onClose}
      save={(v) => (client ? put(`/clients/${client.id}`, v) : post('/clients', v))}
      success={client ? 'Client updated' : 'Client created'}>
      {({ register, formState: { errors } }) => (
        <>
          <Field label="Company name" error={errors.companyName}><input className="input" {...register('companyName')} /></Field>
          <Field label="Contact person" error={errors.contactPerson}><input className="input" {...register('contactPerson')} /></Field>
          <Field label="Email" error={errors.email}><input type="email" className="input" {...register('email')} /></Field>
          <Field label="Phone" error={errors.phone}><input className="input" {...register('phone')} /></Field>
          <Field label="Business category" error={errors.businessCategory}><input className="input" {...register('businessCategory')} /></Field>
          <Field label="Status"><select className="input" {...register('status')}><Options values={CLIENT_STATUS} /></select></Field>
          <Field label="Address" error={errors.address} className="sm:col-span-2"><input className="input" {...register('address')} /></Field>
          <Field label="Internal notes" error={errors.notes} className="sm:col-span-2"><textarea rows={3} className="input" {...register('notes')} /></Field>
        </>
      )}
    </FormDialog>
  );
}
