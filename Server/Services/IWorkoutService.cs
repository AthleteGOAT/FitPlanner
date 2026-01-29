using FitPlanner.Server.Dtos;

namespace FitPlanner.Server.Services;

public interface IWorkoutService
{
    Task<List<WorkoutListItemDto>> GetByPlanAsync(Guid planId, CancellationToken ct);
    Task<WorkoutDetailsDto?> GetDetailsAsync(Guid workoutId, CancellationToken ct);
    Task AddExerciseAsync(Guid workoutId, AddExerciseDto dto, CancellationToken ct);
    Task UpdateNotesAsync(Guid workoutId, UpdateWorkoutNotesDto dto, CancellationToken ct);
}