import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { apiClient } from './api';
import type { Goal } from '../types/goal';

// Query keys
export const goalKeys = {
  all: ['goals'] as const,
  details: (id: string) => ['goals', id] as const,
};

//API functions
export const goalService = {
  // Get all goals
 getGoals: () => apiClient<Goal[]>('/goals'),
 getGoal: (id: string) => apiClient<Goal>(`/goals/${id}`),
 createGoal: (goal: Omit<Goal, 'id'>) => apiClient<Goal>('/goals', {
    method: 'POST',
    body: JSON.stringify(goal),
  }),
  updateGoal: (id: string, goal: Goal) => apiClient<void>(`/goals/${id}`, {
    method: 'PUT',
    body: JSON.stringify(goal),
  }),
  deleteGoal: (id: string) => apiClient<void>(`/goals/${id}`, {
    method: 'DELETE',
  }),
};
// React Query hooks
export const useGoals = () => {
  return useQuery({
    queryKey: goalKeys.all, 
    queryFn: goalService.getGoals});
};
