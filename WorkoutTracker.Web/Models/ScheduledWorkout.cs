namespace WorkoutTracker.Web.Models
{
    public class ScheduledWorkout
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public int WorkoutId { get; set; }
        public Workout? Workout { get; set; }

        public DateTime ScheduledDate { get; set; }
        public TimeSpan? ScheduledTimeOfDay { get; set; }

        public bool Completed { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
