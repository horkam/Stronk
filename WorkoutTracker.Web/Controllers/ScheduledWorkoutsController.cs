using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Web.Data;
using WorkoutTracker.Web.Models;
using WorkoutTracker.Web.Models.ViewModels;

namespace WorkoutTracker.Web.Controllers
{
    [Authorize]
    public class ScheduledWorkoutsController : Controller
    {
        private readonly ApplicationDbContext dbContext;
        private readonly UserManager<ApplicationUser> userManager;

        public ScheduledWorkoutsController(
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

        // List view, grouped by date
        public async Task<IActionResult> Index(DateTime? month)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return Challenge();
            }

            // Determine month range
            var targetMonth = month?.Date ?? DateTime.Today;
            var firstOfMonth = new DateTime(targetMonth.Year, targetMonth.Month, 1);
            var firstOfNextMonth = firstOfMonth.AddMonths(1);

            var scheduled = await dbContext.ScheduledWorkouts
                .Include(sw => sw.Workout)
                .Where(sw => sw.UserId == currentUser.Id &&
                             sw.ScheduledDate >= firstOfMonth &&
                             sw.ScheduledDate < firstOfNextMonth)
                .OrderBy(sw => sw.ScheduledDate)
                .ThenBy(sw => sw.ScheduledTimeOfDay)
                .ToListAsync();

            var grouped = scheduled
                .GroupBy(sw => sw.ScheduledDate.Date)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(sw => new ScheduledWorkoutListItemViewModel
                    {
                        Id = sw.Id,
                        ScheduledDate = sw.ScheduledDate,
                        ScheduledTimeOfDay = sw.ScheduledTimeOfDay,
                        WorkoutName = sw.Workout?.Name ?? "(Unknown workout)",
                        Notes = sw.Workout?.Notes,
                        Completed = sw.Completed,
                        CompletedAt = sw.CompletedAt
                    }).ToList()
                );

            ViewBag.CurrentMonth = firstOfMonth;
            ViewBag.PreviousMonth = firstOfMonth.AddMonths(-1);
            ViewBag.NextMonth = firstOfMonth.AddMonths(1);

            return View(grouped);
        }

        // GET: create (optional pre-selected workout)
        public async Task<IActionResult> Create(int? workoutId, DateTime? date)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return Challenge();
            }

            var workouts = await dbContext.Workouts
                .Where(w => w.OwnerUserId == currentUser.Id)
                .OrderBy(w => w.Name)
                .ToListAsync();

            var viewModel = new ScheduledWorkoutEditViewModel
            {
                AvailableWorkouts = workouts,
                ScheduledDate = date?.Date ?? DateTime.Today,

                // defaults for repeat
                RepeatEnabled = false,
                RepeatEveryWeeks = 1,
                RepeatForMonths = 1
            };

            if (workoutId.HasValue)
            {
                var selected = workouts.FirstOrDefault(w => w.Id == workoutId.Value);
                if (selected != null)
                {
                    viewModel.WorkoutId = selected.Id;
                    viewModel.WorkoutName = selected.Name;
                }
            }

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ScheduledWorkoutEditViewModel viewModel)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return Challenge();
            }

            if (!ModelState.IsValid || viewModel.WorkoutId <= 0)
            {
                viewModel.AvailableWorkouts = await dbContext.Workouts
                    .Where(w => w.OwnerUserId == currentUser.Id)
                    .OrderBy(w => w.Name)
                    .ToListAsync();

                return View(viewModel);
            }

            var baseDate = viewModel.ScheduledDate.Date;
            var timeOfDay = viewModel.ScheduledTimeOfDay;

            var repeatEnabled = viewModel.RepeatEnabled;
            var repeatEveryWeeks = viewModel.RepeatEveryWeeks ?? 1;
            var repeatForMonths = viewModel.RepeatForMonths ?? 0;

            var scheduledList = new List<ScheduledWorkout>();

            if (!repeatEnabled || repeatForMonths <= 0 || repeatEveryWeeks <= 0)
            {
                // Single scheduled workout
                scheduledList.Add(new ScheduledWorkout
                {
                    UserId = currentUser.Id,
                    WorkoutId = viewModel.WorkoutId,
                    ScheduledDate = baseDate,
                    ScheduledTimeOfDay = timeOfDay,
                    Completed = false
                });
            }
            else
            {
                // Repeat every N weeks on the same weekday for X months
                var endDate = baseDate.AddMonths(repeatForMonths);

                for (var date = baseDate; date < endDate; date = date.AddDays(7 * repeatEveryWeeks))
                {
                    scheduledList.Add(new ScheduledWorkout
                    {
                        UserId = currentUser.Id,
                        WorkoutId = viewModel.WorkoutId,
                        ScheduledDate = date,
                        ScheduledTimeOfDay = timeOfDay,
                        Completed = false
                    });
                }
            }

            dbContext.ScheduledWorkouts.AddRange(scheduledList);
            await dbContext.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Edit(int id)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return Challenge();
            }

            var scheduled = await dbContext.ScheduledWorkouts
                .Include(sw => sw.Workout)
                .FirstOrDefaultAsync(sw => sw.Id == id && sw.UserId == currentUser.Id);

            if (scheduled == null)
            {
                return NotFound();
            }

            var workouts = await dbContext.Workouts
                .Where(w => w.OwnerUserId == currentUser.Id)
                .OrderBy(w => w.Name)
                .ToListAsync();

            var viewModel = new ScheduledWorkoutEditViewModel
            {
                Id = scheduled.Id,
                WorkoutId = scheduled.WorkoutId,
                WorkoutName = scheduled.Workout?.Name,
                ScheduledDate = scheduled.ScheduledDate,
                ScheduledTimeOfDay = scheduled.ScheduledTimeOfDay,
                Completed = scheduled.Completed,
                CompletedAt = scheduled.CompletedAt,
                AvailableWorkouts = workouts
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ScheduledWorkoutEditViewModel viewModel)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return Challenge();
            }

            var scheduled = await dbContext.ScheduledWorkouts
                .FirstOrDefaultAsync(sw => sw.Id == id && sw.UserId == currentUser.Id);

            if (scheduled == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid || viewModel.WorkoutId <= 0)
            {
                viewModel.AvailableWorkouts = await dbContext.Workouts
                    .Where(w => w.OwnerUserId == currentUser.Id)
                    .OrderBy(w => w.Name)
                    .ToListAsync();

                return View(viewModel);
            }

            scheduled.WorkoutId = viewModel.WorkoutId;
            scheduled.ScheduledDate = viewModel.ScheduledDate.Date;
            scheduled.ScheduledTimeOfDay = viewModel.ScheduledTimeOfDay;
            scheduled.Completed = viewModel.Completed;
            scheduled.CompletedAt = viewModel.Completed
                ? viewModel.CompletedAt ?? DateTime.UtcNow
                : null;

            await dbContext.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return Challenge();
            }

            var scheduled = await dbContext.ScheduledWorkouts
                .FirstOrDefaultAsync(sw => sw.Id == id && sw.UserId == currentUser.Id);

            if (scheduled == null)
            {
                return NotFound();
            }

            dbContext.ScheduledWorkouts.Remove(scheduled);
            await dbContext.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
