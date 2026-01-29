namespace FitPlanner.Server.Notifications;

public sealed class WorkoutEventPublisher
{
    private readonly List<IWorkoutObserver> _observers;

    public WorkoutEventPublisher(IEnumerable<IWorkoutObserver> observers)
        => _observers = observers.ToList();

    public Task NotifyWorkoutUpdatedAsync(Guid workoutId, CancellationToken ct)
        => Task.WhenAll(_observers.Select(o => o.OnWorkoutUpdatedAsync(workoutId, ct)));
}