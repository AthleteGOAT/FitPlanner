using FitPlanner.Server.Data;
using FitPlanner.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace FitPlanner.Server.Commands;

public sealed class AddExerciseCommand : ICommand
{
    private readonly AppDbContext _db;
    private readonly Guid _workoutId;
    private readonly ExerciseEntry _entry;

    public AddExerciseCommand(AppDbContext db, Guid workoutId, ExerciseEntry entry)
        => (_db, _workoutId, _entry) = (db, workoutId, entry);

    public async Task ExecuteAsync(CancellationToken ct)
    {
        var workout = await _db.Workouts.FirstOrDefaultAsync(w => w.Id == _workoutId, ct);
        if (workout is null) throw new InvalidOperationException("Workout not found.");

        _entry.WorkoutId = workout.Id;
        _db.ExerciseEntries.Add(_entry);
        await _db.SaveChangesAsync(ct);
    }
}