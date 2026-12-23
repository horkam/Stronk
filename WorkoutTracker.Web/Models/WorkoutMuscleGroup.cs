using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.Web.Models
{
    public class WorkoutMuscleGroup
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// Whether this muscle group is active and should show in dropdowns.
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Optional flag if you want to distinguish “core” system groups from user-added ones.
        /// </summary>
        public bool IsDefault { get; set; } = true;

        public ICollection<WorkoutMotion> Motions { get; set; } = new List<WorkoutMotion>();
    }
}
