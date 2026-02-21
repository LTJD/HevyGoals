import { Form, FormField, FormMessage, FormItem, FormLabel, FormControl, FormDescription } from "@/components/ui/form";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { Calendar } from "@/components/ui/calendar";
import { Select, SelectContent,SelectItem,SelectTrigger,SelectValue } from "@/components/ui/select";
import { CalendarIcon, X} from "lucide-react";
import { Popover, PopoverContent, PopoverTrigger } from "@/components/ui/popover";
import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import { format } from "date-fns";
import goalSchema, { type GoalFormData } from "../schemas/goalSchema";
import { useState } from "react";
import { useCreateGoal } from "@/services/goalService";
import type { Goal, GoalType } from "@/types/goal";

interface GoalFormProps {
    onSuccess?: () => void;
}

export default function GoalForm({ onSuccess }: GoalFormProps) {
    const createGoal = useCreateGoal();

    function onSubmit(data: GoalFormData) {
        createGoal.mutate({
            name: data.name,
            description: data.description,
            type: data.type as GoalType,
            targetValue: data.targetValue,
            targetDate: data.targetDate.toISOString(),
            startDate: data.startDate ? data.startDate.toISOString() : undefined,
        },
        {
            onSuccess: () => {
                form.reset();
                onSuccess?.();
            },
        }
    );
}

    const form = useForm<GoalFormData>(
        {
            resolver: zodResolver(goalSchema),
            defaultValues: {
                name: '',
                description: '',
                targetDate: new Date(),
                type: 0,
                targetValue: 0,
            }
        }
    );

    const [datePickerOpen, setDatePickerOpen] = useState(false);
    const [startDatePickerOpen, setStartDatePickerOpen] = useState(false);

    return (
        <Form {...form}>
            <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-4">
                <FormField control={form.control} name="name" render={({ field }) => (
                    <FormItem>
                        <FormLabel>Name</FormLabel>
                        <FormControl>
                            <Input placeholder="Goal name" {...field} />
                        </FormControl>
                        <FormMessage />
                    </FormItem>
                )} />
                <FormField control={form.control} name="description" render={({ field }) => (
                    <FormItem>
                        <FormLabel>Description</FormLabel>
                        <FormControl>
                            <Textarea placeholder="Goal description" {...field} />
                        </FormControl>
                        <FormMessage />
                    </FormItem>
                )} />
                <FormField control={form.control} name="type" render={({ field }) => (
                    <FormItem>
                        <FormLabel>Goal Type</FormLabel>
                        <FormControl>
                            <Select onValueChange={(value) => field.onChange(Number(value))} defaultValue={field.value.toString()}>
                                <SelectTrigger className="w-full">
                                    <SelectValue placeholder="Goal type" />
                                </SelectTrigger>
                                <SelectContent>
                                    <SelectItem value="0">Number of workouts</SelectItem>
                                    <SelectItem value="1">Minutes trained</SelectItem>
                                    <SelectItem value="2">Max weight lifted</SelectItem>
                                    <SelectItem value="3">Max repetitions</SelectItem>
                                    <SelectItem value="4">One rep max</SelectItem>
                                </SelectContent>
                            </Select>
                        </FormControl>
                        <FormMessage />
                    </FormItem>
                )} />
                <FormField control={form.control} name="targetValue" render={({ field }) => (
                    <FormItem>
                        <FormLabel>Target Value</FormLabel>
                        <FormControl>
                            <Input type="number" placeholder="Target value" {...field} onChange={(e) => field.onChange(Number(e.target.value))} />
                        </FormControl>
                        <FormMessage />
                    </FormItem>
                )} />
                <FormField control={form.control} name="startDate" render={({ field }) => (
                    <FormItem>
                        <FormLabel>Start Date</FormLabel>
                        <FormDescription>Optional - if not set, goal will count from January 1st of the target year</FormDescription>
                        <Popover open={startDatePickerOpen} onOpenChange={setStartDatePickerOpen}>
                            <PopoverTrigger asChild>
                                <FormControl>
                                    <Button variant="outline" className="w-full justify-start text-left font-normal" >
                                        <CalendarIcon className="mr-2 h-4 w-4" />
                                        {field.value ? (
                                            <>
                                            {format(field.value, "PPP")}
                                            <button type="button"
                                            className="ml-auto" 
                                            onClick={(e) => {
                                                e.stopPropagation();
                                                field.onChange(undefined);
                                            }}
                                            ><X className="ml-auto h-4 w-4 opacity-50 hover:opacity-100" /></button>
                                            </>) : (<span>Select date</span>)}
                                    </Button>
                                </FormControl>
                            </PopoverTrigger>
                            <PopoverContent className="w-auto p-0">
                                <Calendar
                                    mode="single"
                                    selected={field.value}
                                    onSelect={(date) => {
                                        field.onChange(date);
                                        setStartDatePickerOpen(false);
                                    }}
                                    />
                            </PopoverContent>
                        </Popover>
                        <FormMessage />
                    </FormItem>
                )} />
                <FormField control={form.control} name="targetDate" render={({ field }) => (
                    <FormItem>
                        <FormLabel>Target Date</FormLabel>
                        <Popover open={datePickerOpen} onOpenChange={setDatePickerOpen}>
                            <PopoverTrigger asChild>
                                <FormControl>
                                    <Button variant="outline" className="w-full justify-start text-left font-normal" >
                                        <CalendarIcon className="mr-2 h-4 w-4" />
                                        {field.value ? format(field.value, "PPP") : <span>Select date</span>}
                                    </Button>
                                </FormControl>
                            </PopoverTrigger>
                            <PopoverContent className="w-auto p-0">
                                <Calendar
                                 mode="single"
                                 selected={field.value}
                                 onSelect={(date) => {
                                    field.onChange(date);
                                    setDatePickerOpen(false);
                                 }} 
                                 disabled={(date) => date < new Date()} />
                            </PopoverContent>
                        </Popover>
                        <FormMessage />
                    </FormItem>
                )}/>
                <Button type="submit" variant="default" size="lg">Create Goal</Button>
            </form>
        </Form>
    );
}