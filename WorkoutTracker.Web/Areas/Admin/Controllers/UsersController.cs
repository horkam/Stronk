using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Web.Models;

namespace WorkoutTracker.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;

        public UsersController(UserManager<ApplicationUser> userManager)
        {
            this.userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var users = await userManager.Users
                .OrderBy(u => u.Email)
                .ToListAsync();

            var viewModel = new List<UserListItemViewModel>();

            foreach (var user in users)
            {
                var roles = await userManager.GetRolesAsync(user);
                viewModel.Add(new UserListItemViewModel
                {
                    UserId = user.Id,
                    Email = user.Email ?? "",
                    DisplayName = user.DisplayName ?? "",
                    Roles = string.Join(", ", roles),
                    LockoutEnd = user.LockoutEnd
                });
            }

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleLockout(string id)
        {
            var user = await userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            if (user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow)
            {
                // Unlock user
                user.LockoutEnd = null;
            }
            else
            {
                // Lock user for a long time
                user.LockoutEnd = DateTimeOffset.UtcNow.AddYears(100);
            }

            await userManager.UpdateAsync(user);
            return RedirectToAction(nameof(Index));
        }
    }

    public class UserListItemViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Roles { get; set; } = string.Empty;
        public DateTimeOffset? LockoutEnd { get; set; }

        public bool IsLockedOut =>
            LockoutEnd.HasValue && LockoutEnd.Value > DateTimeOffset.UtcNow;
    }
}
