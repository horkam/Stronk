using System;
using System.Collections.Generic;

namespace WorkoutTracker.Web.Models.ViewModels
{
    public class ScheduledWorkoutListItemViewModel
    {
        public int Id { get; set; }

        public DateTime ScheduledDate { get; set; }
        public TimeSpan? ScheduledTimeOfDay { get; set; }

        public string WorkoutName { get; set; } = string.Empty;
        public string? Notes { get; set; }

        public bool Completed { get; set; }
        public DateTime? CompletedAt { get; set; }

        public string DisplayTime =>
            ScheduledTimeOfDay.HasValue
                ? DateTime.Today.Add(ScheduledTimeOfDay.Value).ToString("hh\\:mm tt")
                : "";
    }

    public class ScheduledWorkoutEditViewModel
    {
        public int? Id { get; set; }

        public int WorkoutId { get; set; }
        public string? WorkoutName { get; set; }

        public DateTime ScheduledDate { get; set; } = DateTime.Today;
        public TimeSpan? ScheduledTimeOfDay { get; set; }

        public bool Completed { get; set; }
        public DateTime? CompletedAt { get; set; }

        // For dropdown of the user’s workouts
        public IEnumerable<Workout> AvailableWorkouts { get; set; } = new List<Workout>();

        // 🔁 Repeat options (used on Create)
        public bool RepeatEnabled { get; set; }

        /// <summary>
        /// Repeat every N weeks (default 1).
        /// </summary>
        public int? RepeatEveryWeeks { get; set; } = 1;

        /// <summary>
        /// How many months into the future to generate this recurring workout.
        /// e.g. 3 = keep scheduling on this weekday for 3 months.
        /// </summary>
        public int? RepeatForMonths { get; set; } = 1;
    }
}
