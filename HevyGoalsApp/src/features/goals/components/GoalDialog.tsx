import {Dialog,DialogContent,DialogHeader,DialogTitle} from '@/components/ui/dialog';
import GoalForm from './GoalForm';

interface GoalDialogProps {
    open: boolean;
    onClose: () => void;
}

export default function GoalDialog({ open, onClose }: GoalDialogProps) {
    return (
        <Dialog open={open} onOpenChange={onClose}>
            <DialogContent>
                <DialogHeader>
                    <DialogTitle>Create New Goal</DialogTitle>
                </DialogHeader>
                <GoalForm  onSuccess={onClose}/>
            </DialogContent>
        </Dialog>
    );
}