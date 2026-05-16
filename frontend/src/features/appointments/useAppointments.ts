import { useQuery } from '@tanstack/react-query';
import { api } from '../../api/client';
import type { AppointmentDetailResponse } from '../../api/types';
import { useAuth } from '../../hooks/useAuth';

interface AppointmentFilters {
  customerName?: string;
  fromDate?: string;
  toDate?: string;
}

export function useAppointments(filters?: AppointmentFilters) {
  const { token } = useAuth();

  return useQuery({
    queryKey: ['appointments', filters],
    queryFn: () => {
      const params = new URLSearchParams();
      if (filters?.customerName) params.set('customerName', filters.customerName);
      if (filters?.fromDate) params.set('fromDate', filters.fromDate);
      if (filters?.toDate) params.set('toDate', filters.toDate);

      const query = params.toString();
      const path = `/appointments${query ? `?${query}` : ''}`;
      return api.get<AppointmentDetailResponse[]>(path, token);
    },
    enabled: !!token,
  });
}
