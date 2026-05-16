import { useMutation, useQueryClient } from '@tanstack/react-query';
import { api } from '../../api/client';
import type { CreateAppointmentRequest, AppointmentResponse } from '../../api/types';
import { useAuth } from '../../hooks/useAuth';

export function useCreateAppointment() {
  const { token } = useAuth();
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (data: CreateAppointmentRequest) =>
      api.post<AppointmentResponse>('/appointments', data, token),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['appointments'] });
    },
  });
}
