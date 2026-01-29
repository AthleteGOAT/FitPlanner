namespace FitPlanner.Server.Notifications;

public interface IWorkoutObserver
{
    Task OnWorkoutUpdatedAsync(Guid workoutId, CancellationToken ct);
}