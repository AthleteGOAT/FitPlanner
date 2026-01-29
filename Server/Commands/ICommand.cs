namespace FitPlanner.Server.Commands;

public interface ICommand
{
    Task ExecuteAsync(CancellationToken ct);
}