using System.Collections.Generic;

namespace WorkoutTracker.Web.Models.ViewModels
{
    public class WorkoutEditViewModel
    {
        public int? Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? Notes { get; set; }

        public List<WorkoutExerciseItemViewModel> WorkoutExercises { get; set; }
            = new List<WorkoutExerciseItemViewModel>();

        public IEnumerable<WorkoutMotion> AvailableMotions { get; set; }
            = new List<WorkoutMotion>();
    }
}
