namespace WorkoutTracker.Web.Models.ViewModels
{
    public class WorkoutMotionsIndexRowViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? PrimaryMuscleGroup { get; set; }
        public string? Description { get; set; }

        public bool IsApproved { get; set; }
        public bool IsDefault { get; set; }
    }

    public class WorkoutMotionsIndexViewModel
    {
        public List<WorkoutMotionsIndexRowViewModel> ApprovedMotions { get; set; }
            = new List<WorkoutMotionsIndexRowViewModel>();

        public List<WorkoutMotionsIndexRowViewModel> UserMotions { get; set; }
            = new List<WorkoutMotionsIndexRowViewModel>();
    }
}
