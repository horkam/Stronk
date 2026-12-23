using Microsoft.AspNetCore.Identity;

namespace WorkoutTracker.Web.Models
{
    public class ApplicationUser : IdentityUser
    {
        // You can add more profile fields later if you want
        public string? DisplayName { get; set; }
    }
}
