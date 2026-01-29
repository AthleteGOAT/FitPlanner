using System;
using System.ComponentModel.DataAnnotations;

namespace FitPlanner.Shared.Models;

public class ExerciseEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid WorkoutId { get; set; }

    [Required, StringLength(80)]
    public string ExerciseName { get; set; } = string.Empty;

    [Range(1, 50)]
    public int Sets { get; set; } = 3;

    [Range(1, 100)]
    public int Reps { get; set; } = 10;

    [Range(0, 500)]
    public double WeightKg { get; set; } = 0;
}