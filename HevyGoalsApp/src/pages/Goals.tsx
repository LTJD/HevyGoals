import GoalList from "@/features/goals/components/GoalList"
import GoalDialog from "@/features/goals/components/GoalDialog"
import { Button } from "@/components/ui/button"
import { useState } from "react";

export default function Goals() {
  const [createDialogOpen, setCreateDialogOpen] = useState(false);
  return (
    <div className="container mx-auto p-4">
      <div className="flex flex-col md:flex-row md:items-center md:justify-between mb-6 gap-4">
        <div>
          <h1 className="text-3xl font-bold">Your Goals</h1>
          <p className="text-gray-500">Track and manage your goals effectively</p>
        </div>
        <Button onClick={() => setCreateDialogOpen(true)} variant="default" size="lg" className="mb-4">Create New Goal</Button>
      </div>
      <GoalList />
      <GoalDialog open={createDialogOpen} onClose={() => setCreateDialogOpen(false)} />
    </div>
  )
}