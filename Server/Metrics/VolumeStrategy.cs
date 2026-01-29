using FitPlanner.Shared.Models;

namespace FitPlanner.Server.Metrics;

public sealed class VolumeStrategy : IWorkoutMetricStrategy
{
    public double Compute(Workout workout)
        => workout.Exercises.Sum(e => e.Sets * e.Reps * e.WeightKg);
}