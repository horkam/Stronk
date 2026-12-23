using System;

namespace WorkoutTracker.Web.Models
{
    public class WorkoutSet
    {
        public int Id { get; set; }

        public int WorkoutSessionId { get; set; }
        public WorkoutSession? WorkoutSession { get; set; }

        public int WorkoutExerciseId { get; set; }
        public WorkoutExercise? WorkoutExercise { get; set; }

        public int SetNumber { get; set; }

        // Targets based on the template
        public int TargetReps { get; set; }
        public double? TargetWeight { get; set; }

        // Actuals, filled as user goes
        public int? ActualReps { get; set; }
        public double? ActualWeight { get; set; }

        public bool IsCompleted { get; set; }

        public string? Notes { get; set; }
    }
}
