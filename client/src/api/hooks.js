import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { errorMessage, get } from './client';
import { useToast } from '../components/ui/Toast';

export const useApi = (url, params, options) =>
  useQuery({ queryKey: [url, params ?? {}], queryFn: () => get(url, params), placeholderData: keepPreviousData, ...options });


export const useRecord = (url, options) =>
  useQuery({ queryKey: [url], queryFn: () => get(url), ...options });



export function useAction(action, { success, onSuccess, silentError } = {}) {
  const queryClient = useQueryClient();
  const toast = useToast();
  return useMutation({
    mutationFn: action,
    onSuccess: async (data, variables) => {
      if (success) toast.success(success);
      onSuccess?.(data, variables);
      await queryClient.invalidateQueries();
    },
    onError: (error) => { if (!silentError) toast.error(errorMessage(error)); },
  });
}
