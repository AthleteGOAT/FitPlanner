using FitPlanner.Server.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitPlanner.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _db;

    public DashboardController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<DashboardDto>> Get()
    {
        var plansQuery = _db.WorkoutPlans
            .AsNoTracking()
            .Include(p => p.Workouts)
                .ThenInclude(w => w.Exercises);

        var plans = await plansQuery
            .OrderByDescending(p => p.CreatedAtUtc)
            .Take(6)
            .Select(p => new PlanCardDto(
                p.Id,
                p.Name,
                p.Goal.ToString(),
                p.CreatedAtUtc,
                p.Workouts.Count,
                p.Workouts
                    .OrderByDescending(w => w.Date)
                    .FirstOrDefault()!.Date
            ))
            .ToListAsync();

        var totalPlans = await _db.WorkoutPlans.AsNoTracking().CountAsync();
        var totalWorkouts = await _db.Workouts.AsNoTracking().CountAsync();
        var totalExercises = await _db.ExerciseEntries.AsNoTracking().CountAsync();

        // Următorul workout (cel mai apropiat >= azi)
        var today = DateOnly.FromDateTime(DateTime.Today);

        var nextWorkout = await _db.Workouts
            .AsNoTracking()
            .Where(w => w.Date >= today)
            .OrderBy(w => w.Date)
            .Select(w => new NextWorkoutDto(
                w.Id,
                w.WorkoutPlanId,
                w.Date,
                w.Exercises.Count
            ))
            .FirstOrDefaultAsync();

        // Ultimele workouts
        var recentWorkouts = await _db.Workouts
            .AsNoTracking()
            .OrderByDescending(w => w.Date)
            .Take(8)
            .Select(w => new WorkoutRowDto(
                w.Id,
                w.WorkoutPlanId,
                w.Date,
                w.Exercises.Count,
                w.Notes
            ))
            .ToListAsync();

        return new DashboardDto(totalPlans, totalWorkouts, totalExercises, nextWorkout, plans, recentWorkouts);
    }

    public record DashboardDto(
        int TotalPlans,
        int TotalWorkouts,
        int TotalExercises,
        NextWorkoutDto? NextWorkout,
        List<PlanCardDto> RecentPlans,
        List<WorkoutRowDto> RecentWorkouts
    );

    public record PlanCardDto(
        Guid Id,
        string Name,
        string Goal,
        DateTime CreatedAtUtc,
        int WorkoutsCount,
        DateOnly? LastWorkoutDate
    );

    public record NextWorkoutDto(
        Guid Id,
        Guid WorkoutPlanId,
        DateOnly Date,
        int ExercisesCount
    );

    public record WorkoutRowDto(
        Guid Id,
        Guid WorkoutPlanId,
        DateOnly Date,
        int ExercisesCount,
        string? Notes
    );
}
