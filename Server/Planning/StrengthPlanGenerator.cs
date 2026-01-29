using FitPlanner.Shared.Models;

namespace FitPlanner.Server.Planning;

public sealed class StrengthPlanGenerator : IPlanGenerator
{
    public WorkoutPlan Generate(string planName)
    {
        var plan = new WorkoutPlan { Name = planName, Goal = GoalType.Strength };

        // 3 zile/săpt. exemplu
        plan.Workouts.Add(new Workout
        {
            WorkoutPlanId = plan.Id,
            Date = DateOnly.FromDateTime(DateTime.Today),
            Notes = "Strength Day A",
            Exercises =
            {
                new ExerciseEntry { WorkoutId = Guid.Empty, ExerciseName = "Back Squat", Sets = 5, Reps = 5, WeightKg = 0 },
                new ExerciseEntry { WorkoutId = Guid.Empty, ExerciseName = "Bench Press", Sets = 5, Reps = 5, WeightKg = 0 }
            }
        });

        plan.Workouts.Add(new Workout
        {
            WorkoutPlanId = plan.Id,
            Date = DateOnly.FromDateTime(DateTime.Today.AddDays(2)),
            Notes = "Strength Day B",
            Exercises =
            {
                new ExerciseEntry { WorkoutId = Guid.Empty, ExerciseName = "Deadlift", Sets = 5, Reps = 3, WeightKg = 0 },
                new ExerciseEntry { WorkoutId = Guid.Empty, ExerciseName = "Overhead Press", Sets = 5, Reps = 5, WeightKg = 0 }
            }
        });

        plan.Workouts.Add(new Workout
        {
            WorkoutPlanId = plan.Id,
            Date = DateOnly.FromDateTime(DateTime.Today.AddDays(4)),
            Notes = "Strength Day C",
            Exercises =
            {
                new ExerciseEntry { WorkoutId = Guid.Empty, ExerciseName = "Front Squat", Sets = 4, Reps = 6, WeightKg = 0 },
                new ExerciseEntry { WorkoutId = Guid.Empty, ExerciseName = "Pull-ups", Sets = 4, Reps = 8, WeightKg = 0 }
            }
        });

        return plan;
    }
}