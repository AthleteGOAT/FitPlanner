using FitPlanner.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace FitPlanner.Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<WorkoutPlan> WorkoutPlans => Set<WorkoutPlan>();
    public DbSet<Workout> Workouts => Set<Workout>();
    public DbSet<ExerciseEntry> ExerciseEntries => Set<ExerciseEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // DateOnly <-> string for SQLite
        modelBuilder.Entity<Workout>()
            .Property(w => w.Date)
            .HasConversion(
                d => d.ToString("yyyy-MM-dd"),
                s => DateOnly.ParseExact(s, "yyyy-MM-dd"))
            .HasMaxLength(10);

        modelBuilder.Entity<WorkoutPlan>()
            .HasMany(p => p.Workouts)
            .WithOne()
            .HasForeignKey(w => w.WorkoutPlanId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Workout>()
            .HasMany(w => w.Exercises)
            .WithOne()
            .HasForeignKey(e => e.WorkoutId)
            .OnDelete(DeleteBehavior.Cascade);

        base.OnModelCreating(modelBuilder);
    }
}