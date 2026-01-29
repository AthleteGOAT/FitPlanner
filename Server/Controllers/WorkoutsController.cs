using FitPlanner.Server.Dtos;
using FitPlanner.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitPlanner.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkoutsController : ControllerBase
{
    private readonly IWorkoutService _svc;

    public WorkoutsController(IWorkoutService svc) => _svc = svc;

    [HttpGet("byPlan/{planId:guid}")]
    public async Task<ActionResult<List<WorkoutListItemDto>>> GetByPlan(Guid planId, CancellationToken ct)
        => Ok(await _svc.GetByPlanAsync(planId, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WorkoutDetailsDto>> GetDetails(Guid id, CancellationToken ct)
    {
        var dto = await _svc.GetDetailsAsync(id, ct);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPatch("{id:guid}/notes")]
    public async Task<ActionResult> UpdateNotes(Guid id, UpdateWorkoutNotesDto dto, CancellationToken ct)
    {
        await _svc.UpdateNotesAsync(id, dto, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/exercises")]
    public async Task<ActionResult> AddExercise(Guid id, AddExerciseDto dto, CancellationToken ct)
    {
        await _svc.AddExerciseAsync(id, dto, ct);
        return Ok();
    }
}