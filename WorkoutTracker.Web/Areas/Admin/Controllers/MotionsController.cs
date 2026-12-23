using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Web.Data;
using WorkoutTracker.Web.Models;
using WorkoutTracker.Web.Models.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WorkoutTracker.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class MotionsController : Controller
    {
        private readonly ApplicationDbContext dbContext;
        private readonly UserManager<ApplicationUser> userManager;

        public MotionsController(
            ApplicationDbContext dbContext,
            UserManager<ApplicationUser> userManager)
        {
            this.dbContext = dbContext;
            this.userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var motions = await dbContext.WorkoutMotions
                .Include(motion => motion.CreatedByUser)
                .Include(motion => motion.PrimaryMuscleGroup)
                .OrderBy(motion => motion.Name)
                .ToListAsync();

            var model = new AdminWorkoutMotionsIndexViewModel
            {
                ApprovedMotions = motions
                    .Where(motion => motion.IsApproved)
                    .Select(motion => new AdminMotionRowViewModel
                    {
                        Id = motion.Id,
                        Name = motion.Name,
                        PrimaryMuscleGroup = motion.PrimaryMuscleGroup != null
                            ? motion.PrimaryMuscleGroup.Name
                            : string.Empty,
                        Description = motion.Description,
                        IsDefault = motion.IsDefault,
                        IsApproved = motion.IsApproved,
                        CreatedByDisplayName =
                            motion.CreatedByUser != null
                                ? (string.IsNullOrWhiteSpace(motion.CreatedByUser.DisplayName)
                                    ? (motion.CreatedByUser.Email ?? "User")
                                    : motion.CreatedByUser.DisplayName)
                                : "System"
                    })
                    .ToList(),

                UserMotions = motions
                    .Where(motion => !motion.IsApproved)
                    .Select(motion => new AdminMotionRowViewModel
                    {
                        Id = motion.Id,
                        Name = motion.Name,
                        PrimaryMuscleGroup = motion.PrimaryMuscleGroup != null
                            ? motion.PrimaryMuscleGroup.Name
                            : string.Empty,
                        Description = motion.Description,
                        IsDefault = motion.IsDefault,
                        IsApproved = motion.IsApproved,
                        CreatedByDisplayName =
                            motion.CreatedByUser != null
                                ? (string.IsNullOrWhiteSpace(motion.CreatedByUser.DisplayName)
                                    ? (motion.CreatedByUser.Email ?? "User")
                                    : motion.CreatedByUser.DisplayName)
                                : "System"
                    })
                    .ToList()
            };

            return View(model);
        }


        // GET: Admin/Motions/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.PrimaryMuscleGroups = await GetPrimaryMuscleGroupSelectListAsync();
            return View();
        }

        // POST: Admin/Motions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkoutMotion motion)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.PrimaryMuscleGroups = await GetPrimaryMuscleGroupSelectListAsync();
                return View(motion);
            }

            var adminUser = await userManager.GetUserAsync(User);

            motion.CreatedByUserId = adminUser?.Id;
            motion.IsApproved = true;  // admin-created => auto-approved
            motion.IsDefault = true;   // admin-created => default by default

            dbContext.WorkoutMotions.Add(motion);
            await dbContext.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var motion = await dbContext.WorkoutMotions.FindAsync(id);
            if (motion == null)
            {
                return NotFound();
            }

            motion.IsApproved = true;
            await dbContext.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleDefault(int id)
        {
            var motion = await dbContext.WorkoutMotions.FindAsync(id);
            if (motion == null)
            {
                return NotFound();
            }

            motion.IsDefault = !motion.IsDefault;
            await dbContext.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> GetPrimaryMuscleGroupSelectListAsync()
        {
            var muscleGroups = await dbContext.WorkoutMuscleGroups
                .Where(muscleGroup => muscleGroup.IsActive)
                .OrderBy(muscleGroup => muscleGroup.Name)
                .ToListAsync();

            var selectList = muscleGroups
                .Select(muscleGroup => new SelectListItem
                {
                    Value = muscleGroup.Id.ToString(),
                    Text = muscleGroup.Name
                })
                .ToList();

            // Optional: add a “please select” at the top
            selectList.Insert(0, new SelectListItem
            {
                Value = "",
                Text = "-- Select Primary Muscle Group --"
            });

            return selectList;
        }

    }
}
