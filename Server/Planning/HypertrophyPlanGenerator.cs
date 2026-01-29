using FitPlanner.Shared.Models;

namespace FitPlanner.Server.Planning;

public sealed class HypertrophyPlanGenerator : IPlanGenerator
{
    public WorkoutPlan Generate(string planName)
    {
        var plan = new WorkoutPlan { Name = planName, Goal = GoalType.Hypertrophy };

        plan.Workouts.Add(new Workout
        {
            WorkoutPlanId = plan.Id,
            Date = DateOnly.FromDateTime(DateTime.Today),
            Notes = "Upper Body",
            Exercises =
            {
                new ExerciseEntry { WorkoutId = Guid.Empty, ExerciseName = "Incline DB Press", Sets = 4, Reps = 10, WeightKg = 0 },
                new ExerciseEntry { WorkoutId = Guid.Empty, ExerciseName = "Lat Pulldown", Sets = 4, Reps = 12, WeightKg = 0 }
            }
        });

        plan.Workouts.Add(new Workout
        {
            WorkoutPlanId = plan.Id,
            Date = DateOnly.FromDateTime(DateTime.Today.AddDays(1)),
            Notes = "Lower Body",
            Exercises =
            {
                new ExerciseEntry { WorkoutId = Guid.Empty, ExerciseName = "Leg Press", Sets = 4, Reps = 12, WeightKg = 0 },
                new ExerciseEntry { WorkoutId = Guid.Empty, ExerciseName = "RDL", Sets = 4, Reps = 10, WeightKg = 0 }
            }
        });

        return plan;
    }
}