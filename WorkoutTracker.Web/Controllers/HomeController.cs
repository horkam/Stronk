using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Web.Data;
using WorkoutTracker.Web.Models;
using WorkoutTracker.Web.Models.ViewModels;

namespace WorkoutTracker.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext dbContext;
        private readonly UserManager<ApplicationUser> userManager;

        public HomeController(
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

        public async Task<IActionResult> Index()
        {
            var model = new HomeDashboardViewModel
            {
                IsAuthenticated = User.Identity?.IsAuthenticated ?? false
            };

            if (!model.IsAuthenticated)
            {
                // Not logged in: just show basic landing
                return View(model);
            }

            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return View(model);
            }

            var today = DateTime.Today;
            var endDate = today.AddDays(14); // next 7 days including today

            var scheduled = await dbContext.ScheduledWorkouts
                .Include(sw => sw.Workout)
                .Where(sw => sw.UserId == currentUser.Id
                             && sw.ScheduledDate >= today
                             && sw.ScheduledDate < endDate)
                .OrderBy(sw => sw.ScheduledDate)
                .ThenBy(sw => sw.ScheduledTimeOfDay)
                .ToListAsync();

            var byDate = scheduled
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

            for (int i = 0; i < 14; i++)
            {
                var date = today.AddDays(i);
                byDate.TryGetValue(date.Date, out var listForDay);

                model.Next7Days.Add(new DayScheduleViewModel
                {
                    Date = date,
                    ScheduledWorkouts = listForDay ?? new List<ScheduledWorkoutListItemViewModel>()
                });
            }

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
