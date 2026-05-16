import { useQuery } from '@tanstack/react-query';
import { api } from '../../api/client';
import type { HaircutTypeResponse } from '../../api/types';
import { useAuth } from '../../hooks/useAuth';

export function useHaircutTypes() {
  const { token } = useAuth();

  return useQuery({
    queryKey: ['haircutTypes'],
    queryFn: () => api.get<HaircutTypeResponse[]>('/haircut-types', token),
    enabled: !!token,
    staleTime: 5 * 60 * 1000, // haircut types rarely change
  });
}
