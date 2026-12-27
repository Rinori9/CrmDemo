import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { Button, ErrorState, Modal, Spinner } from '../ui';
import { useAction } from '../../api/hooks';
import { errorMessage } from '../../api/client';


export function FormDialog({ title, lookups = [], onClose, ...form }) {
  const failed = lookups.find((q) => q.isError);
  return (
    <Modal title={title} onClose={onClose}>
      {failed ? <ErrorState error={failed.error} onRetry={failed.refetch} />
        : lookups.some((q) => q.isPending) ? <Spinner />
          : <FormBody onClose={onClose} {...form} />}
    </Modal>
  );
}

function FormBody({ schema, defaults, save, success, onClose, children }) {
  const form = useForm({ resolver: zodResolver(schema), defaultValues: defaults });
  const mutation = useAction(save, { success, onSuccess: onClose, silentError: true });
  return (
    <form noValidate onSubmit={form.handleSubmit((values) => mutation.mutate(values))}>
      <div className="grid gap-4 sm:grid-cols-2">{children(form)}</div>
      {mutation.isError && <p className="mt-4 rounded-lg bg-red-50 p-3 text-sm text-red-700" role="alert">{errorMessage(mutation.error)}</p>}
      <div className="mt-6 flex justify-end gap-2">
        <Button variant="secondary" onClick={onClose}>Cancel</Button>
        <Button type="submit" loading={mutation.isPending}>Save</Button>
      </div>
    </form>
  );
}
