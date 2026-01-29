using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FitPlanner.Shared.Models;

public class WorkoutPlan
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    public GoalType Goal { get; set; } = GoalType.General;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public List<Workout> Workouts { get; set; } = new();
}