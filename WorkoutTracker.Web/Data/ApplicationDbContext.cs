using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Web.Models;

namespace WorkoutTracker.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<WorkoutMotion> WorkoutMotions { get; set; } = default!;
    public DbSet<Workout> Workouts { get; set; } = default!;
    public DbSet<WorkoutExercise> WorkoutExercises { get; set; } = default!;
    public DbSet<ScheduledWorkout> ScheduledWorkouts { get; set; } = default!;
    public DbSet<UserConnection> UserConnections { get; set; } = default!;
    public DbSet<WorkoutSession> WorkoutSessions { get; set; } = default!;
    public DbSet<WorkoutSet> WorkoutSets { get; set; } = default!;
    public DbSet<WorkoutMuscleGroup> WorkoutMuscleGroups { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // UserConnection: prevent multiple cascades between users
        modelBuilder.Entity<UserConnection>()
            .HasOne(connection => connection.RequesterUser)
            .WithMany()
            .HasForeignKey(connection => connection.RequesterUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<UserConnection>()
            .HasOne(connection => connection.TargetUser)
            .WithMany()
            .HasForeignKey(connection => connection.TargetUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // WorkoutExercise relationships
        modelBuilder.Entity<WorkoutExercise>()
            .HasOne(exercise => exercise.Workout)
            .WithMany(workout => workout.WorkoutExercises)
            .HasForeignKey(exercise => exercise.WorkoutId);

        modelBuilder.Entity<WorkoutExercise>()
            .HasOne(exercise => exercise.WorkoutMotion)
            .WithMany()
            .HasForeignKey(exercise => exercise.WorkoutMotionId);

        // Here is the important bit: avoid multiple cascade paths

        // When a user is deleted, DO NOT cascade delete their workouts automatically.
        // (You can handle cleanup manually if you ever support user deletion.)
        modelBuilder.Entity<Workout>()
            .HasOne(workout => workout.OwnerUser)
            .WithMany()
            .HasForeignKey(workout => workout.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Also, DO NOT cascade delete ScheduledWorkouts when a user is deleted
        // to avoid a second cascade path from AspNetUsers.
        modelBuilder.Entity<ScheduledWorkout>()
            .HasOne(scheduled => scheduled.User)
            .WithMany()
            .HasForeignKey(scheduled => scheduled.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // We let Workout -> ScheduledWorkout stay cascade (default),
        // so deleting a Workout will delete its scheduled instances.

        modelBuilder.Entity<UserConnection>()
        .HasOne(x => x.RequesterUser)
        .WithMany()
        .HasForeignKey(x => x.RequesterUserId)
        .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<UserConnection>()
            .HasOne(x => x.TargetUser)
            .WithMany()
            .HasForeignKey(x => x.TargetUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkoutExercise>()
            .HasOne(x => x.Workout)
            .WithMany(w => w.WorkoutExercises)
            .HasForeignKey(x => x.WorkoutId);

        modelBuilder.Entity<WorkoutExercise>()
            .HasOne(x => x.WorkoutMotion)
            .WithMany()
            .HasForeignKey(x => x.WorkoutMotionId);

        modelBuilder.Entity<Workout>()
            .HasOne(w => w.OwnerUser)
            .WithMany()
            .HasForeignKey(w => w.OwnerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ScheduledWorkout>()
            .HasOne(sw => sw.User)
            .WithMany()
            .HasForeignKey(sw => sw.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // New: WorkoutSession
        modelBuilder.Entity<WorkoutSession>()
            .HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkoutSession>()
            .HasOne(s => s.Workout)
            .WithMany()
            .HasForeignKey(s => s.WorkoutId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WorkoutSession>()
            .HasOne(s => s.ScheduledWorkout)
            .WithMany()
            .HasForeignKey(s => s.ScheduledWorkoutId)
            .OnDelete(DeleteBehavior.Restrict);

        // New: WorkoutSet
        modelBuilder.Entity<WorkoutSet>()
            .HasOne(ws => ws.WorkoutSession)
            .WithMany(s => s.WorkoutSets)
            .HasForeignKey(ws => ws.WorkoutSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WorkoutSet>()
            .HasOne(ws => ws.WorkoutExercise)
            .WithMany()
            .HasForeignKey(ws => ws.WorkoutExerciseId)
            .OnDelete(DeleteBehavior.Restrict);

        // Muscle groups
        modelBuilder.Entity<WorkoutMuscleGroup>(entity =>
        {
            entity.Property(muscleGroup => muscleGroup.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(muscleGroup => muscleGroup.Description)
                  .HasMaxLength(500);
        });

        // Motion → MuscleGroup (many-to-one)
        modelBuilder.Entity<WorkoutMotion>()
            .HasOne(motion => motion.PrimaryMuscleGroup)
            .WithMany(group => group.Motions)
            .HasForeignKey(motion => motion.PrimaryMuscleGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        //Seed default muscle groups
        modelBuilder.Entity<WorkoutMuscleGroup>().HasData(
            new WorkoutMuscleGroup { Id = 1, Name = "Chest", IsActive = true, IsDefault = true },
            new WorkoutMuscleGroup { Id = 2, Name = "Back", IsActive = true, IsDefault = true },
            new WorkoutMuscleGroup { Id = 3, Name = "Shoulders", IsActive = true, IsDefault = true },
            new WorkoutMuscleGroup { Id = 4, Name = "Biceps", IsActive = true, IsDefault = true },
            new WorkoutMuscleGroup { Id = 5, Name = "Triceps", IsActive = true, IsDefault = true },
            new WorkoutMuscleGroup { Id = 6, Name = "Quads", IsActive = true, IsDefault = true },
            new WorkoutMuscleGroup { Id = 7, Name = "Hamstrings", IsActive = true, IsDefault = true },
            new WorkoutMuscleGroup { Id = 8, Name = "Glutes", IsActive = true, IsDefault = true },
            new WorkoutMuscleGroup { Id = 9, Name = "Calves", IsActive = true, IsDefault = true },
            new WorkoutMuscleGroup { Id = 10, Name = "Core", IsActive = true, IsDefault = true }
        );

    }
}
