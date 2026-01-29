using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FitPlanner.Shared.Models;

public class Workout
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid WorkoutPlanId { get; set; }

    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [StringLength(250)]
    public string? Notes { get; set; }

    public List<ExerciseEntry> Exercises { get; set; } = new();
}