using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Web.Data;
using WorkoutTracker.Web.Models;
using WorkoutTracker.Web.Models.ViewModels;

namespace WorkoutTracker.Web.Controllers
{
    [Authorize]
    public class WorkoutMotionsController : Controller
    {
        private readonly ApplicationDbContext dbContext;
        private readonly UserManager<ApplicationUser> userManager;

        public WorkoutMotionsController(
            ApplicationDbContext dbContext,
            UserManager<ApplicationUser> userManager)
        {
            this.dbContext = dbContext;
            this.userManager = userManager;
        }

        private Task<ApplicationUser?> GetCurrentUserAsync()
        {
            return userManager.GetUserAsync(User);
        }

        // helper to build the muscle-group dropdown
        private async Task<List<SelectListItem>> GetPrimaryMuscleGroupSelectListAsync()
        {
            var muscleGroups = await dbContext.WorkoutMuscleGroups
                .Where(m => m.IsActive)
                .OrderBy(m => m.Name)
                .ToListAsync();

            var selectList = muscleGroups
                .Select(m => new SelectListItem
                {
                    Value = m.Id.ToString(),
                    Text = m.Name
                })
                .ToList();

            selectList.Insert(0, new SelectListItem
            {
                Value = "",
                Text = "-- Select Primary Muscle Group --"
            });

            return selectList;
        }

        public async Task<IActionResult> Index()
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return Challenge();
            }

            // Load motions relevant to this user:
            // - Approved motions (site-wide)
            // - Their own motions (even if unapproved)
            var motions = await dbContext.WorkoutMotions
                .Where(motion =>
                    motion.IsApproved ||
                    motion.CreatedByUserId == currentUser.Id)
                .Include(motion => motion.PrimaryMuscleGroup)   // <-- important for Name
                .OrderByDescending(motion => motion.IsApproved)
                .ThenBy(motion => motion.Name)
                .ToListAsync();

            var model = new WorkoutMotionsIndexViewModel
            {
                ApprovedMotions = motions
                    .Where(motion => motion.IsApproved)
                    .Select(motion => new WorkoutMotionsIndexRowViewModel
                    {
                        Id = motion.Id,
                        Name = motion.Name,
                        PrimaryMuscleGroup = motion.PrimaryMuscleGroup != null
                            ? motion.PrimaryMuscleGroup.Name
                            : string.Empty,
                        Description = motion.Description,
                        IsApproved = motion.IsApproved,
                        IsDefault = motion.IsDefault
                    })
                    .ToList(),

                // User motions = user-created and not yet approved
                UserMotions = motions
                    .Where(motion => !motion.IsApproved &&
                                     motion.CreatedByUserId == currentUser.Id)
                    .Select(motion => new WorkoutMotionsIndexRowViewModel
                    {
                        Id = motion.Id,
                        Name = motion.Name,
                        PrimaryMuscleGroup = motion.PrimaryMuscleGroup != null
                            ? motion.PrimaryMuscleGroup.Name
                            : string.Empty,
                        Description = motion.Description,
                        IsApproved = motion.IsApproved,
                        IsDefault = motion.IsDefault
                    })
                    .ToList()
            };

            ViewBag.ErrorMessage = TempData["ErrorMessage"];
            ViewBag.SuccessMessage = TempData["SuccessMessage"];

            return View(model);
        }

        // GET: /WorkoutMotions/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.PrimaryMuscleGroups = await GetPrimaryMuscleGroupSelectListAsync();
            return View();
        }

        // POST: /WorkoutMotions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkoutMotion motion)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.PrimaryMuscleGroups = await GetPrimaryMuscleGroupSelectListAsync();
                return View(motion);
            }

            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            motion.CreatedByUserId = user.Id;
            motion.IsDefault = false;
            motion.IsApproved = false;
            // PrimaryMuscleGroupId is bound from the form

            dbContext.WorkoutMotions.Add(motion);
            await dbContext.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Inline create, used by AJAX from workout builder, etc.
        // NOTE: we now accept primaryMuscleGroupId (FK) instead of raw string.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateInline(
            string name,
            int? primaryMuscleGroupId,
            string? description)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest("Name is required.");
            }

            var currentUser = await userManager.GetUserAsync(User);

            var motion = new WorkoutMotion
            {
                Name = name.Trim(),
                PrimaryMuscleGroupId = primaryMuscleGroupId,
                Description = string.IsNullOrWhiteSpace(description)
                    ? null
                    : description.Trim(),
                CreatedByUserId = currentUser?.Id,
                IsDefault = false,
                IsApproved = false
            };

            dbContext.WorkoutMotions.Add(motion);
            await dbContext.SaveChangesAsync();

            return Json(new
            {
                id = motion.Id,
                name = motion.Name
            });
        }

        // POST: /WorkoutMotions/Delete/5
        // Allows a user to delete their own UNAPPROVED motions,
        // as long as they are not used in any workouts.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return Challenge();
            }

            var motion = await dbContext.WorkoutMotions
                .FirstOrDefaultAsync(m =>
                    m.Id == id &&
                    m.CreatedByUserId == currentUser.Id &&
                    !m.IsApproved);

            if (motion == null)
            {
                TempData["ErrorMessage"] = "Motion not found or cannot be deleted.";
                return RedirectToAction(nameof(Index));
            }

            // Prevent deleting motions that are already used in workouts
            var isInUse = await dbContext.WorkoutExercises
                .AnyAsync(we => we.WorkoutMotionId == motion.Id);

            if (isInUse)
            {
                TempData["ErrorMessage"] =
                    "This motion is already used in one or more workouts and cannot be deleted.";
                return RedirectToAction(nameof(Index));
            }

            dbContext.WorkoutMotions.Remove(motion);
            await dbContext.SaveChangesAsync();

            TempData["SuccessMessage"] = "Motion deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
