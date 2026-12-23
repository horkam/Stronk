using System.Collections.Generic;

namespace WorkoutTracker.Web.Models.ViewModels.Admin
{
    public class AdminMotionRowViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string? PrimaryMuscleGroup { get; set; }
        public string? Description { get; set; }

        public bool IsDefault { get; set; }
        public bool IsApproved { get; set; }

        public string? CreatedByUserId { get; set; }
        public string CreatedByDisplayName { get; set; } = "System";
    }

    public class AdminWorkoutMotionsIndexViewModel
    {
        public List<AdminMotionRowViewModel> ApprovedMotions { get; set; }
            = new List<AdminMotionRowViewModel>();

        public List<AdminMotionRowViewModel> UserMotions { get; set; }
            = new List<AdminMotionRowViewModel>();
    }
}
