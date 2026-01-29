using FitPlanner.Shared.Models;

namespace FitPlanner.Server.Metrics;

public interface IWorkoutMetricStrategy
{
    double Compute(Workout workout);
}