namespace WorkoutTracker.Web.Models
{
    public class UserConnection
    {
        public int Id { get; set; }

        public string RequesterUserId { get; set; } = string.Empty;
        public ApplicationUser? RequesterUser { get; set; }

        public string TargetUserId { get; set; } = string.Empty;
        public ApplicationUser? TargetUser { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsAccepted { get; set; }
    }
}
