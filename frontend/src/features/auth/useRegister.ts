import { useMutation } from '@tanstack/react-query';
import { api } from '../../api/client';
import type { RegisterRequest, AuthResponse } from '../../api/types';
import { useAuth } from '../../hooks/useAuth';
import { useNavigate } from 'react-router-dom';

export function useRegister() {
  const { login } = useAuth();
  const navigate = useNavigate();

  return useMutation({
    mutationFn: (data: RegisterRequest) =>
      api.post<AuthResponse>('/auth/register', data),
    onSuccess: (response) => {
      login(response.token);
      navigate('/');
    },
  });
}
