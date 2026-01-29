using System.Net.Http.Json;

namespace FitPlanner.Client.Services;

public class DashboardApi
{
    private readonly HttpClient _http;

    public DashboardApi(HttpClient http) => _http = http;

    public async Task<DashboardDto?> GetAsync()
        => await _http.GetFromJsonAsync<DashboardDto>("api/dashboard");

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