using System;
using System.Collections.Generic;

namespace WorkoutTracker.Web.Models.ViewModels
{
    public class WorkoutSetPerformItemViewModel
    {
        public int Id { get; set; }

        public string MotionName { get; set; } = string.Empty;
        public int SetNumber { get; set; }

        public int TargetReps { get; set; }
        public double? TargetWeight { get; set; }

        public int? ActualReps { get; set; }
        public double? ActualWeight { get; set; }

        public bool IsCompleted { get; set; }
        public string? Notes { get; set; }
    }

    public class WorkoutSessionPerformViewModel
    {
        public int SessionId { get; set; }

        public string WorkoutName { get; set; } = string.Empty;
        public DateTime? ScheduledDate { get; set; }

        public List<WorkoutSetPerformItemViewModel> Sets { get; set; }
            = new List<WorkoutSetPerformItemViewModel>();
    }
}
