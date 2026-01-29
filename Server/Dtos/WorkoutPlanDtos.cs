using FitPlanner.Shared.Models;

namespace FitPlanner.Server.Dtos;

public sealed record WorkoutPlanListItemDto(
    Guid Id,
    string Name,
    GoalType Goal,
    DateTime CreatedAtUtc
);

public sealed record CreateWorkoutPlanDto(
    string Name,
    GoalType Goal
);

public sealed record UpdateWorkoutPlanDto(
    string Name,
    GoalType Goal
);

public sealed record GeneratePlanRequestDto(
    string Name,
    GoalType Goal
);