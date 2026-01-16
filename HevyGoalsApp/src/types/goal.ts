export enum GoalType {
  NrOfWorkouts = 0,
  MinutesTrained = 1,
  MaxWeightLifted = 2,
  Flexibility = 3,
  GeneralFitness = 4
}

export interface Goal {
  id: string;
  name: string;
  description: string;
  targetDate: string;
  startDate?: string;
  type: GoalType;
  targetValue: number;
  currentValue?: number;
  isCompleted: boolean;
}
