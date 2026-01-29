using FitPlanner.Server.Commands;
using FitPlanner.Server.Data;
using FitPlanner.Server.Dtos;
using FitPlanner.Server.Metrics;
using FitPlanner.Server.Notifications;
using FitPlanner.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace FitPlanner.Server.Services;

public sealed class WorkoutService : IWorkoutService
{
    private readonly AppDbContext _db;
    private readonly WorkoutEventPublisher _publisher;

    // Strategy: volum
    private readonly IWorkoutMetricStrategy _metric = new VolumeStrategy();

    public WorkoutService(AppDbContext db, WorkoutEventPublisher publisher)
        => (_db, _publisher) = (db, publisher);

    public async Task<List<WorkoutListItemDto>> GetByPlanAsync(Guid planId, CancellationToken ct)
    {
        return await _db.Workouts
            .AsNoTracking()
            .Where(w => w.WorkoutPlanId == planId)
            .OrderBy(w => w.Date)
            .Select(w => new WorkoutListItemDto(
                w.Id,
                w.WorkoutPlanId,
                w.Date.ToString("yyyy-MM-dd"),
                w.Notes
            ))
            .ToListAsync(ct);
    }

    public async Task<WorkoutDetailsDto?> GetDetailsAsync(Guid workoutId, CancellationToken ct)
    {
        var workout = await _db.Workouts
            .Include(w => w.Exercises)
            .FirstOrDefaultAsync(w => w.Id == workoutId, ct);

        if (workout is null) return null;

        var volume = _metric.Compute(workout);

        return new WorkoutDetailsDto(
            workout.Id,
            workout.WorkoutPlanId,
            workout.Date.ToString("yyyy-MM-dd"),
            workout.Notes,
            workout.Exercises.Select(e => new ExerciseEntryDto(e.Id, e.ExerciseName, e.Sets, e.Reps, e.WeightKg)).ToList(),
            volume
        );
    }

    public async Task AddExerciseAsync(Guid workoutId, AddExerciseDto dto, CancellationToken ct)
    {
        var entry = new ExerciseEntry
        {
            ExerciseName = dto.ExerciseName.Trim(),
            Sets = Math.Clamp(dto.Sets, 1, 50),
            Reps = Math.Clamp(dto.Reps, 1, 100),
            WeightKg = dto.WeightKg < 0 ? 0 : dto.WeightKg
        };

        // Command: adaugare exercițiu
        var cmd = new AddExerciseCommand(_db, workoutId, entry);
        await cmd.ExecuteAsync(ct);

        // Observer: notificăm că workout s-a schimbat
        await _publisher.NotifyWorkoutUpdatedAsync(workoutId, ct);
    }

    public async Task UpdateNotesAsync(Guid workoutId, UpdateWorkoutNotesDto dto, CancellationToken ct)
    {
        var workout = await _db.Workouts.FirstOrDefaultAsync(w => w.Id == workoutId, ct);
        if (workout is null) throw new InvalidOperationException("Workout not found.");

        workout.Notes = dto.Notes;
        await _db.SaveChangesAsync(ct);

        await _publisher.NotifyWorkoutUpdatedAsync(workoutId, ct);
    }
}
