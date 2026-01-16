import { api } from './api';
import { Goal } from '../types/goal';

export const goalService = {
  // Get all goals
  async getGoals(): Promise<Goal[]> {
    const response = await api.get<Goal[]>('/goals');
    return response.data;
  },

  // Get a single goal by id
  async getGoalById(id: string): Promise<Goal> {
    const response = await api.get<Goal>(`/goals/${id}`);
    return response.data;
  },

  // Create a new goal
  async createGoal(goal: Omit<Goal, 'id'>): Promise<Goal> {
    const response = await api.post<Goal>('/goals', goal);
    return response.data;
  },

  // Update an existing goal
  async updateGoal(id: string, goal: Goal): Promise<void> {
    await api.put(`/goals/${id}`, goal);
  },

  // Delete a goal
  async deleteGoal(id: string): Promise<void> {
    await api.delete(`/goals/${id}`);
  },
};
