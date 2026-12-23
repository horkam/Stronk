namespace WorkoutTracker.Web.Models
{
    public class WorkoutExercise
    {
        public int Id { get; set; }

        public int WorkoutId { get; set; }
        public Workout Workout { get; set; } = null!;

        public int WorkoutMotionId { get; set; }
        public WorkoutMotion WorkoutMotion { get; set; } = null!;

        public int DisplayOrder { get; set; }

        public int DefaultSets { get; set; }
        public int DefaultReps { get; set; }
        public double? DefaultWeight { get; set; }

        public ICollection<WorkoutSet> WorkoutSets { get; set; } = new List<WorkoutSet>();
    }
}
