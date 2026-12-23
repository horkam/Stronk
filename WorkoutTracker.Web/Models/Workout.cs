namespace WorkoutTracker.Web.Models
{
    public class Workout
    {
        public int Id { get; set; }

        public string OwnerUserId { get; set; } = string.Empty;
        public ApplicationUser? OwnerUser { get; set; }

        public string Name { get; set; } = string.Empty;      // e.g. "Push Day A"
        public string? Notes { get; set; }

        public ICollection<WorkoutExercise> WorkoutExercises { get; set; }
            = new List<WorkoutExercise>();
    }
}
