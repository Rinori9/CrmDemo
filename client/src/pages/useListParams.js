import { useCallback, useState } from 'react';


export function useListParams(initial = {}) {
  const [params, setParams] = useState({ page: 1, pageSize: 10, ...initial });
  const set = useCallback((key, value) => setParams((p) => ({ ...p, page: 1, [key]: value })), []);
  const setPage = useCallback((page) => setParams((p) => (p.page === page ? p : { ...p, page })), []);
  return [params, set, setPage];
}
