using FitPlanner.Shared.Models;

namespace FitPlanner.Server.Planning;

public interface IPlanGenerator
{
    WorkoutPlan Generate(string planName);
}