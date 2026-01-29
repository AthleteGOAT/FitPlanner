using FitPlanner.Shared.Models;

namespace FitPlanner.Server.Planning;

public static class PlanGeneratorFactory
{
    public static IPlanGenerator Create(GoalType goal) => goal switch
    {
        GoalType.Strength => new StrengthPlanGenerator(),
        GoalType.Hypertrophy => new HypertrophyPlanGenerator(),
        _ => new HypertrophyPlanGenerator() // fallback simplu
    };
}