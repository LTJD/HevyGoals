import { useState } from "react";
import {type Goal } from "@/types/goal";

export default function useGetGoalById(goalId: string) {
    const [goal, setGoal] = useState<Goal | null>(null);
    const [isLodading, setIsLoading] = useState(true);
    return { goal, isLodading };
}