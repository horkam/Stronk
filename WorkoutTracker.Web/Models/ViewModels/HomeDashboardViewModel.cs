using System;
using System.Collections.Generic;

namespace WorkoutTracker.Web.Models.ViewModels
{
    public class DayScheduleViewModel
    {
        public DateTime Date { get; set; }
        public List<ScheduledWorkoutListItemViewModel> ScheduledWorkouts { get; set; }
            = new List<ScheduledWorkoutListItemViewModel>();
    }

    public class HomeDashboardViewModel
    {
        public bool IsAuthenticated { get; set; }

        public List<DayScheduleViewModel> Next7Days { get; set; }
            = new List<DayScheduleViewModel>();
    }
}
