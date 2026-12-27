import axios from 'axios';


export const http = axios.create({
  baseURL: '/api',
  headers: { 'X-Requested-With': 'XMLHttpRequest' },
});

let onUnauthorized = () => {};
export const setUnauthorizedHandler = (handler) => { onUnauthorized = handler; };

http.interceptors.response.use(
  (response) => response,
  (error) => {
    const url = error.config?.url ?? '';
    if (error.response?.status === 401 && !url.startsWith('/auth/')) onUnauthorized();
    return Promise.reject(error);
  },
);

export function errorMessage(error) {
  const data = error?.response?.data;
  if (data?.errors) return Object.values(data.errors).flat().join(' ');
  if (data?.title) return data.title;
  if (error?.response?.status === 429) return 'Too many attempts. Please wait a minute and try again.';
  if (error?.response?.status === 403) return 'You do not have permission to do this.';
  return error?.response ? 'The request failed. Please try again.' : 'Cannot reach the server. Is the API running?';
}


const clean = (params) =>
  Object.fromEntries(Object.entries(params ?? {}).filter(([, v]) => v !== '' && v != null));

export const get = (url, params) => http.get(url, { params: clean(params) }).then((r) => r.data);
export const post = (url, body) => http.post(url, body).then((r) => r.data);
export const put = (url, body) => http.put(url, body).then((r) => r.data);
export const patch = (url, body) => http.patch(url, body).then((r) => r.data);
export const del = (url) => http.delete(url).then((r) => r.data);
