import { useQuery, } from '@tanstack/react-query';
import { apiClient } from './api';
import type { Goal } from '../types/goal';

// Query keys
export const goalKeys = {
  all: ['goals'] as const,
  details: (id: string) => ['goals', id] as const,
};

//API functions
export async function getGoals(): Promise<Goal[]> {
  return apiClient<Goal[]>(`/goals`);
}

// React Query hooks
export const useGoals = () => {
  return useQuery({
    queryKey: goalKeys.all, 
    queryFn: getGoals});
};
