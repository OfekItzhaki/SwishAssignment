import { useMutation } from '@tanstack/react-query';
import { api } from '../../api/client';
import type { LoginRequest, AuthResponse } from '../../api/types';
import { useAuth } from '../../hooks/useAuth';
import { useNavigate } from 'react-router-dom';

export function useLogin() {
  const { login } = useAuth();
  const navigate = useNavigate();

  return useMutation({
    mutationFn: (data: LoginRequest) =>
      api.post<AuthResponse>('/auth/login', data),
    onSuccess: (response) => {
      login(response.token);
      navigate('/');
    },
  });
}
