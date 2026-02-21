import {z} from 'zod';

const goalSchema = z.object({
    name: z.string().min(2, 'Name must be at least 2 characters long'),
    description: z.string().max(500, 'Description must be at most 500 characters long'),
    targetDate: z.date().min(new Date(), 'Target date must be in the future'),
    startDate: z.date().optional(),
    type: z.number().int().min(0).max(4),
    targetValue: z.number().positive('Target value must be a positive number'),
}).refine(
    (data) => {
        if (data.startDate) {
            return data.startDate < data.targetDate;
        }
        return true;
    },
    {
        message: 'Start date must be before target date',
        path: ['startDate'],
    }
);
export type GoalFormData = z.infer<typeof goalSchema>;
export default goalSchema;