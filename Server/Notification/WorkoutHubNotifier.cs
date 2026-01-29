using FitPlanner.Server.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace FitPlanner.Server.Notifications;

public sealed class WorkoutHubNotifier : IWorkoutObserver
{
    private readonly IHubContext<WorkoutHub> _hub;

    public WorkoutHubNotifier(IHubContext<WorkoutHub> hub) => _hub = hub;

    public Task OnWorkoutUpdatedAsync(Guid workoutId, CancellationToken ct)
    {
        // Broadcast către toți clienții
        return _hub.Clients.All.SendAsync("WorkoutUpdated", workoutId.ToString(), cancellationToken: ct);
    }
}