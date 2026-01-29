namespace FitPlanner.Server.Dtos;

public sealed record WorkoutListItemDto(
    Guid Id,
    Guid WorkoutPlanId,
    string Date,      // yyyy-MM-dd
    string? Notes
);

public sealed record WorkoutDetailsDto(
    Guid Id,
    Guid WorkoutPlanId,
    string Date,
    string? Notes,
    List<ExerciseEntryDto> Exercises,
    double Volume
);

public sealed record ExerciseEntryDto(
    Guid Id,
    string ExerciseName,
    int Sets,
    int Reps,
    double WeightKg
);

public sealed record AddExerciseDto(
    string ExerciseName,
    int Sets,
    int Reps,
    double WeightKg
);

public sealed record UpdateWorkoutNotesDto(string? Notes);