import { useMutation, useQueryClient } from '@tanstack/react-query';
import { api } from '../../api/client';
import type { EditAppointmentRequest, AppointmentResponse } from '../../api/types';
import { useAuth } from '../../hooks/useAuth';

export function useEditAppointment() {
  const { token } = useAuth();
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, data }: { id: number; data: EditAppointmentRequest }) =>
      api.put<AppointmentResponse>(`/appointments/${id}`, data, token),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['appointments'] });
    },
  });
}
