import { z } from 'zod';

export const required = (label, max = 200) =>
  z.string().trim().min(1, `${label} is required`).max(max, `${label} is too long`);
export const optional = (max) => z.string().trim().max(max, `Maximum ${max} characters`);
export const email = z.string().trim().min(1, 'Email is required').max(256).pipe(z.email('Enter a valid email address'));
export const password = z.string().regex(
  /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{10,128}$/,
  'At least 10 characters with upper case, lower case and a digit',
);
export const nullIfEmpty = (value) => (value === '' ? null : value);
