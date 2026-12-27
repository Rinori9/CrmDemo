import { createContext, useCallback, useContext, useEffect, useState } from 'react';
import { useQueryClient } from '@tanstack/react-query';
import { get, post, setUnauthorizedHandler } from '../api/client';

const AuthContext = createContext(null);
export const useAuth = () => useContext(AuthContext);

export function AuthProvider({ children }) {
  const queryClient = useQueryClient();
  const [state, setState] = useState({ user: null, loading: true });

  const clearSession = useCallback(() => {
    queryClient.clear(); 
    setState({ user: null, loading: false });
  }, [queryClient]);

  useEffect(() => {
    setUnauthorizedHandler(clearSession);
    get('/auth/me')
      .then((user) => setState({ user, loading: false }))
      .catch(() => setState({ user: null, loading: false }));
  }, [clearSession]);

  const login = async (credentials) => {
    const user = await post('/auth/login', credentials);
    queryClient.clear();
    setState({ user, loading: false });
  };

  const logout = async () => {
    try {
      await post('/auth/logout');
    } catch (error) {
      
      if (error.response?.status !== 401) throw error;
    }
    clearSession();
  };

  const isStaff = state.user?.role === 'SuperAdmin' || state.user?.role === 'Manager';

  return <AuthContext.Provider value={{ ...state, isStaff, login, logout }}>{children}</AuthContext.Provider>;
}
