using FitPlanner.Server.Dtos;

namespace FitPlanner.Server.Services;

public sealed class LoggingWorkoutService : IWorkoutService
{
    private readonly IWorkoutService _inner;
    private readonly ILogger<LoggingWorkoutService> _logger;

    public LoggingWorkoutService(IWorkoutService inner, ILogger<LoggingWorkoutService> logger)
        => (_inner, _logger) = (inner, logger);

    public Task<List<WorkoutListItemDto>> GetByPlanAsync(Guid planId, CancellationToken ct)
    {
        _logger.LogInformation("GetByPlanAsync: {PlanId}", planId);
        return _inner.GetByPlanAsync(planId, ct);
    }

    public Task<WorkoutDetailsDto?> GetDetailsAsync(Guid workoutId, CancellationToken ct)
    {
        _logger.LogInformation("GetDetailsAsync: {WorkoutId}", workoutId);
        return _inner.GetDetailsAsync(workoutId, ct);
    }

    public async Task AddExerciseAsync(Guid workoutId, AddExerciseDto dto, CancellationToken ct)
    {
        _logger.LogInformation("AddExerciseAsync: {WorkoutId} {Exercise} {Sets}x{Reps} {Kg}kg",
            workoutId, dto.ExerciseName, dto.Sets, dto.Reps, dto.WeightKg);

        await _inner.AddExerciseAsync(workoutId, dto, ct);
    }

    public async Task UpdateNotesAsync(Guid workoutId, UpdateWorkoutNotesDto dto, CancellationToken ct)
    {
        _logger.LogInformation("UpdateNotesAsync: {WorkoutId} NotesLength={Len}",
            workoutId, dto.Notes?.Length ?? 0);

        await _inner.UpdateNotesAsync(workoutId, dto, ct);
    }
}