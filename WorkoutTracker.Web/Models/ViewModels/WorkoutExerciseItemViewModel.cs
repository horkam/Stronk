namespace WorkoutTracker.Web.Models.ViewModels
{
    public class WorkoutExerciseItemViewModel
    {
        public int? Id { get; set; }

        public int WorkoutMotionId { get; set; }
        public string? MotionName { get; set; }

        public int DisplayOrder { get; set; }

        public int DefaultSets { get; set; }
        public int DefaultReps { get; set; }
        public double? DefaultWeight { get; set; }
    }
}
