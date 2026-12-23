using System;
using System.Collections.Generic;

namespace WorkoutTracker.Web.Models
{
    public class WorkoutSession
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public int WorkoutId { get; set; }
        public Workout? Workout { get; set; }

        public int? ScheduledWorkoutId { get; set; }
        public ScheduledWorkout? ScheduledWorkout { get; set; }

        public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAtUtc { get; set; }
        public bool IsCompleted { get; set; }

        public ICollection<WorkoutSet> WorkoutSets { get; set; } = new List<WorkoutSet>();
    }
}
