using FitPlanner.Server.Data;
using FitPlanner.Server.Dtos;
using FitPlanner.Server.Planning;
using FitPlanner.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitPlanner.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlansController : ControllerBase
{
    private readonly AppDbContext _db;

    public PlansController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<WorkoutPlanListItemDto>>> GetAll(CancellationToken ct)
    {
        var items = await _db.WorkoutPlans
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAtUtc)
            .Select(p => new WorkoutPlanListItemDto(p.Id, p.Name, p.Goal, p.CreatedAtUtc))
            .ToListAsync(ct);

        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WorkoutPlan>> GetById(Guid id, CancellationToken ct)
    {
        var plan = await _db.WorkoutPlans
            .Include(p => p.Workouts)
                .ThenInclude(w => w.Exercises)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

        return plan is null ? NotFound() : Ok(plan);
    }

    [HttpPost]
    public async Task<ActionResult<WorkoutPlanListItemDto>> Create(CreateWorkoutPlanDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return BadRequest("Name is required.");

        var plan = new WorkoutPlan
        {
            Name = dto.Name.Trim(),
            Goal = dto.Goal,
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.WorkoutPlans.Add(plan);
        await _db.SaveChangesAsync(ct);

        return Ok(new WorkoutPlanListItemDto(plan.Id, plan.Name, plan.Goal, plan.CreatedAtUtc));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Update(Guid id, UpdateWorkoutPlanDto dto, CancellationToken ct)
    {
        var plan = await _db.WorkoutPlans.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (plan is null) return NotFound();

        plan.Name = string.IsNullOrWhiteSpace(dto.Name) ? plan.Name : dto.Name.Trim();
        plan.Goal = dto.Goal;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct)
    {
        var plan = await _db.WorkoutPlans.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (plan is null) return NotFound();

        _db.WorkoutPlans.Remove(plan);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // ✅ Generate endpoint (Factory Method)
    [HttpPost("generate")]
    public async Task<ActionResult<WorkoutPlanListItemDto>> Generate(GeneratePlanRequestDto dto, CancellationToken ct)
    {
        var name = string.IsNullOrWhiteSpace(dto.Name) ? "Generated Plan" : dto.Name.Trim();

        IPlanGenerator generator = PlanGeneratorFactory.Create(dto.Goal);
        WorkoutPlan plan = generator.Generate(name);
        plan.CreatedAtUtc = DateTime.UtcNow;

        // IMPORTANT: WorkoutId-urile din generator sunt placeholder. EF va seta corect FK dacă fixăm legăturile.
        foreach (var w in plan.Workouts)
        {
            w.WorkoutPlanId = plan.Id;
            foreach (var e in w.Exercises)
                e.WorkoutId = w.Id;
        }

        _db.WorkoutPlans.Add(plan);
        await _db.SaveChangesAsync(ct);

        return Ok(new WorkoutPlanListItemDto(plan.Id, plan.Name, plan.Goal, plan.CreatedAtUtc));
    }
}
