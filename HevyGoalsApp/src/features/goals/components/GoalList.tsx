import { useGoals } from "@/services/goalService";
import GoalCard, { GoalCardSkeleton} from "./GoalCard";

export default function GoalList() {
    const { data: goals, isLoading, error } = useGoals();
    if (isLoading) return (
        <div className="space-y-4">
            <GoalCardSkeleton />
            <GoalCardSkeleton />
        </div>
    );
    if (error){ 
        return <p>Error loading goals 😰</p>;
    }
    if (!goals || goals.length === 0) {
        return <p>Let's create your first goal 🎯</p>;
    }

    return (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {goals?.map((goal) => (
                <GoalCard key={goal.id} goal={goal} edit={() => {}} delete={() => {}} />
            ))}
        </div>
    );
}