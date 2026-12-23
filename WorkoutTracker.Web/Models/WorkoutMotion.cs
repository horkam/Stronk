namespace WorkoutTracker.Web.Models
{
    public class WorkoutMotion
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? PrimaryMuscleGroupId { get; set; }
        public WorkoutMuscleGroup? PrimaryMuscleGroup { get; set; }
        public bool IsDefault { get; set; }
        public bool IsApproved { get; set; }
        public string? CreatedByUserId { get; set; }
        public ApplicationUser? CreatedByUser { get; set; }
    }
}
