import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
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

export async function createGoal(goal: Omit<Goal, 'id' | 'currentValue' | 'isCompleted'>): Promise<Goal> {
  return apiClient<Goal>(`/goals`, {
    method: 'POST',
    body: JSON.stringify(goal),
  });
}

// React Query hooks
export const useGoals = () => {
  return useQuery({
    queryKey: goalKeys.all, 
    queryFn: getGoals});
};

// Mutation hook
export const useCreateGoal = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: createGoal,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: goalKeys.all });
    },
  });
};
