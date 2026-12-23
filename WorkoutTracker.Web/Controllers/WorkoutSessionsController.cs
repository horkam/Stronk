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
    public class WorkoutSessionsController : Controller
    {
        private readonly ApplicationDbContext dbContext;
        private readonly UserManager<ApplicationUser> userManager;

        public WorkoutSessionsController(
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

        // 🔹 Start a session from a ScheduledWorkout
        public async Task<IActionResult> Start(int scheduledWorkoutId)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return Challenge();
            }

            var scheduled = await dbContext.ScheduledWorkouts
                .Include(sw => sw.Workout)
                    .ThenInclude(w => w.WorkoutExercises)
                .FirstOrDefaultAsync(sw => sw.Id == scheduledWorkoutId &&
                                           sw.UserId == currentUser.Id);

            if (scheduled == null)
            {
                return NotFound();
            }

            // Check if a session already exists for this scheduled workout
            var existingSession = await dbContext.WorkoutSessions
                .Include(s => s.WorkoutSets)
                .FirstOrDefaultAsync(s =>
                    s.ScheduledWorkoutId == scheduledWorkoutId &&
                    s.UserId == currentUser.Id);

            if (existingSession != null)
            {
                return RedirectToAction(nameof(Perform), new { id = existingSession.Id });
            }

            // Create new session + sets
            var session = new WorkoutSession
            {
                UserId = currentUser.Id,
                WorkoutId = scheduled.WorkoutId,
                ScheduledWorkoutId = scheduled.Id,
                StartedAtUtc = DateTime.UtcNow,
                IsCompleted = false
            };

            var workoutExercises = scheduled.Workout!.WorkoutExercises
                .OrderBy(we => we.DisplayOrder)
                .ToList();

            foreach (var exercise in workoutExercises)
            {
                var setsCount = exercise.DefaultSets <= 0 ? 1 : exercise.DefaultSets;

                for (int i = 1; i <= setsCount; i++)
                {
                    var set = new WorkoutSet
                    {
                        WorkoutSession = session,
                        WorkoutExerciseId = exercise.Id,
                        SetNumber = i,
                        TargetReps = exercise.DefaultReps,
                        TargetWeight = exercise.DefaultWeight,
                        IsCompleted = false
                    };

                    session.WorkoutSets.Add(set);
                }
            }

            dbContext.WorkoutSessions.Add(session);
            await dbContext.SaveChangesAsync();

            return RedirectToAction(nameof(Perform), new { id = session.Id });
        }

        // 🔹 Perform GET
        public async Task<IActionResult> Perform(int id)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return Challenge();
            }

            var session = await dbContext.WorkoutSessions
                .Include(s => s.Workout)
                    .ThenInclude(w => w.WorkoutExercises)
                        .ThenInclude(we => we.WorkoutMotion)
                .Include(s => s.WorkoutSets)
                    .ThenInclude(ws => ws.WorkoutExercise)
                .Include(s => s.ScheduledWorkout)
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == currentUser.Id);

            if (session == null)
            {
                return NotFound();
            }

            var viewModel = new WorkoutSessionPerformViewModel
            {
                SessionId = session.Id,
                WorkoutName = session.Workout?.Name ?? "Workout",
                ScheduledDate = session.ScheduledWorkout?.ScheduledDate
            };

            // Flatten sets with motion names
            var setsWithMotion = session.WorkoutSets
                .OrderBy(ws => ws.WorkoutExercise!.DisplayOrder)
                .ThenBy(ws => ws.SetNumber)
                .ToList();

            foreach (var set in setsWithMotion)
            {
                var motionName = set.WorkoutExercise?.WorkoutMotion?.Name ?? "Exercise";

                viewModel.Sets.Add(new WorkoutSetPerformItemViewModel
                {
                    Id = set.Id,
                    MotionName = motionName,
                    SetNumber = set.SetNumber,
                    TargetReps = set.TargetReps,
                    TargetWeight = set.TargetWeight,
                    ActualReps = set.ActualReps,
                    ActualWeight = set.ActualWeight,
                    IsCompleted = set.IsCompleted,
                    Notes = set.Notes
                });
            }

            return View(viewModel);
        }

        // 🔹 Perform POST (save progress)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Perform(WorkoutSessionPerformViewModel viewModel)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return Challenge();
            }

            var session = await dbContext.WorkoutSessions
                .Include(s => s.WorkoutSets)
                .Include(s => s.ScheduledWorkout)
                .FirstOrDefaultAsync(s => s.Id == viewModel.SessionId &&
                                           s.UserId == currentUser.Id);

            if (session == null)
            {
                return NotFound();
            }

            // Update sets
            var setLookup = session.WorkoutSets.ToDictionary(ws => ws.Id);

            foreach (var item in viewModel.Sets)
            {
                if (!setLookup.TryGetValue(item.Id, out var set))
                {
                    continue;
                }

                set.ActualReps = item.ActualReps;
                set.ActualWeight = item.ActualWeight;
                set.IsCompleted = item.IsCompleted;
                set.Notes = item.Notes;
            }

            // Mark session complete if all sets done
            var allCompleted = session.WorkoutSets.All(ws => ws.IsCompleted);
            session.IsCompleted = allCompleted;

            if (allCompleted && !session.CompletedAtUtc.HasValue)
            {
                session.CompletedAtUtc = DateTime.UtcNow;

                if (session.ScheduledWorkout != null)
                {
                    session.ScheduledWorkout.Completed = true;
                    session.ScheduledWorkout.CompletedAt = DateTime.UtcNow;
                }
            }

            await dbContext.SaveChangesAsync();

            // You could redirect back to the same page or to the schedule/home
            return RedirectToAction("Index", "ScheduledWorkouts");
        }
    }
}
