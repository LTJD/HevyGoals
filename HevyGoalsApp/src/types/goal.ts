 const GoalType = {
  NrOfWorkouts: 0,
  MinutesTrained: 1,
  MaxWeightLifted: 2,
  MaxRepetitions: 3,
  OneRepMax: 4
} as const;

type GoalType = typeof GoalType[keyof typeof GoalType];

export { GoalType };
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
