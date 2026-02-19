import type { Goal } from "@/types/goal";
import { Card, CardContent, CardFooter, CardHeader, CardTitle } from "@/components/ui/card";
import { Progress } from "@/components/ui/progress";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { FaPenToSquare, FaTrashCan} from "react-icons/fa6";
import { Skeleton } from "@/components/ui/skeleton";
import { format} from 'date-fns'



interface GoalCardProps {
    goal: Goal;
    edit: (goalId: string) => void;
    delete: (goalId: string) => void;
}

export default function GoalCard({ goal, edit: editGoal, delete: deleteGoal }: Readonly<GoalCardProps>) {
    
    return (
        <Card className="w-full">
            <CardHeader>
                <CardTitle>{goal.name}</CardTitle>
                <Badge variant="outline">{goal.isCompleted ? "Completed" : "In Progress"}</Badge>
                <Badge variant="outline">{goal.type}</Badge>
            </CardHeader>
            <CardContent>
                <p className="text-sm text-muted-foreground mb-2">{goal.description}</p>
                <Progress value={goal.currentValue || 0} max={goal.targetValue} className="mb-2" />
                <p className="text-xs text-muted-foreground">Target Date: {format(new Date(goal.targetDate), "yyyy-MM-dd" )}</p>
            </CardContent>
            <CardFooter>
                <Button variant="outline" size="xs" onClick={() => editGoal(goal.id)}><FaPenToSquare/></Button>
                <Button variant="outline" size="xs" onClick={() => deleteGoal(goal.id)}><FaTrashCan/></Button>
            </CardFooter>
        </Card>
    );

}

export function GoalCardSkeleton() {
    return (
        <Card className="w-full animate-pulse">
            <Skeleton className="h-6 w-1/2 mb-2" />
            <Skeleton className="h-4 w-1/4 mb-2" />
            <Skeleton className="h-4 w-1/4 mb-2" />
            <Skeleton className="h-4 w-full mb-2" />
        </Card>
    );
}