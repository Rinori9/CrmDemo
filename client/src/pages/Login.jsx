import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Button, Field } from '../components/ui';
import { email } from '../components/forms/schemas';
import { useAuth } from '../auth/AuthContext';
import { errorMessage } from '../api/client';

const schema = z.object({ email, password: z.string().min(1, 'Password is required') });

export default function Login() {
  const { login } = useAuth();
  const [error, setError] = useState('');
  const { register, handleSubmit, formState: { errors, isSubmitting } } = useForm({
    resolver: zodResolver(schema), defaultValues: { email: '', password: '' },
  });
  const submit = async (values) => {
    setError('');
    try { await login(values); } catch (e) { setError(errorMessage(e)); }
  };

  return (
    <div className="grid min-h-screen lg:grid-cols-2">
      <div className="hidden flex-col justify-between bg-slate-900 p-12 text-slate-300 lg:flex">
        <p className="text-xl font-semibold text-white">Relata CRM</p>
        <div>
          <h2 className="text-4xl font-semibold leading-tight text-white">Every client, project and follow-up in one place.</h2>
          <p className="mt-4 max-w-md">Built for software teams that want clear ownership, visible progress and a shared history of each account.</p>
        </div>
        <p className="text-sm">Prototype for demonstration</p>
      </div>
      <main className="flex items-center justify-center p-6">
        <form noValidate onSubmit={handleSubmit(submit)} className="w-full max-w-sm space-y-4">
          <div>
            <h1 className="text-2xl font-semibold">Sign in</h1>
            <p className="mt-1 text-sm text-slate-500">Use your work account.</p>
          </div>
          <Field label="Email" error={errors.email}><input type="email" autoComplete="username" className="input" {...register('email')} /></Field>
          <Field label="Password" error={errors.password}><input type="password" autoComplete="current-password" className="input" {...register('password')} /></Field>
          {error && <p role="alert" className="rounded-lg bg-red-50 p-3 text-sm text-red-700">{error}</p>}
          <Button type="submit" className="w-full" loading={isSubmitting}>Sign in</Button>
        </form>
      </main>
    </div>
  );
}
