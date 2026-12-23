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
    public class WorkoutsController : Controller
    {
        private readonly ApplicationDbContext dbContext;
        private readonly UserManager<ApplicationUser> userManager;

        public WorkoutsController(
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
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return Challenge();
            }

            var workouts = await dbContext.Workouts
                .Where(workout => workout.OwnerUserId == currentUser.Id)
                .Include(workout => workout.WorkoutExercises)
                .OrderBy(workout => workout.Name)
                .ToListAsync();

            return View(workouts);
        }

        public async Task<IActionResult> Create()
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return Challenge();
            }

            var availableMotions = await dbContext.WorkoutMotions
                .Where(motion =>
                    motion.IsApproved ||
                    motion.CreatedByUserId == currentUser.Id)
                .OrderBy(motion => motion.Name)
                .ToListAsync();

            var viewModel = new WorkoutEditViewModel
            {
                AvailableMotions = availableMotions
            };

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkoutEditViewModel viewModel)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                viewModel.AvailableMotions = await dbContext.WorkoutMotions
                    .Where(motion => motion.IsApproved)
                    .OrderBy(motion => motion.Name)
                    .ToListAsync();

                return View(viewModel);
            }

            var workout = new Workout
            {
                OwnerUserId = currentUser.Id,
                Name = viewModel.Name,
                Notes = viewModel.Notes
            };

            var validExercises = viewModel.WorkoutExercises
                .Where(exercise => exercise.WorkoutMotionId > 0)
                .OrderBy(exercise => exercise.DisplayOrder)
                .ToList();

            foreach (var exerciseModel in validExercises)
            {
                var workoutExercise = new WorkoutExercise
                {
                    Workout = workout,
                    WorkoutMotionId = exerciseModel.WorkoutMotionId,
                    DisplayOrder = exerciseModel.DisplayOrder,
                    DefaultSets = exerciseModel.DefaultSets,
                    DefaultReps = exerciseModel.DefaultReps,
                    DefaultWeight = exerciseModel.DefaultWeight
                };

                workout.WorkoutExercises.Add(workoutExercise);
            }

            dbContext.Workouts.Add(workout);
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

            var workout = await dbContext.Workouts
                .Include(w => w.WorkoutExercises)
                .ThenInclude(exercise => exercise.WorkoutMotion)
                .FirstOrDefaultAsync(w => w.Id == id && w.OwnerUserId == currentUser.Id);

            if (workout == null)
            {
                return NotFound();
            }

            var availableMotions = await dbContext.WorkoutMotions
                .Where(motion =>
                    motion.IsApproved ||
                    motion.CreatedByUserId == currentUser.Id)
                .OrderBy(motion => motion.Name)
                .ToListAsync();

            var viewModel = new WorkoutEditViewModel
            {
                Id = workout.Id,
                Name = workout.Name,
                Notes = workout.Notes,
                AvailableMotions = availableMotions,
                WorkoutExercises = workout.WorkoutExercises
                    .OrderBy(exercise => exercise.DisplayOrder)
                    .Select(exercise => new WorkoutExerciseItemViewModel
                    {
                        Id = exercise.Id,
                        WorkoutMotionId = exercise.WorkoutMotionId,
                        MotionName = exercise.WorkoutMotion?.Name,
                        DisplayOrder = exercise.DisplayOrder,
                        DefaultSets = exercise.DefaultSets,
                        DefaultReps = exercise.DefaultReps,
                        DefaultWeight = exercise.DefaultWeight
                    })
                    .ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WorkoutEditViewModel viewModel)
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return Challenge();
            }

            var workout = await dbContext.Workouts
                .Include(w => w.WorkoutExercises)
                .FirstOrDefaultAsync(w => w.Id == id && w.OwnerUserId == currentUser.Id);

            if (workout == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                viewModel.AvailableMotions = await dbContext.WorkoutMotions
                    .Where(motion => motion.IsApproved)
                    .OrderBy(motion => motion.Name)
                    .ToListAsync();

                return View(viewModel);
            }

            workout.Name = viewModel.Name;
            workout.Notes = viewModel.Notes;

            dbContext.WorkoutExercises.RemoveRange(workout.WorkoutExercises);

            var validExercises = viewModel.WorkoutExercises
                .Where(exercise => exercise.WorkoutMotionId > 0)
                .OrderBy(exercise => exercise.DisplayOrder)
                .ToList();

            foreach (var exerciseModel in validExercises)
            {
                var workoutExercise = new WorkoutExercise
                {
                    WorkoutId = workout.Id,
                    WorkoutMotionId = exerciseModel.WorkoutMotionId,
                    DisplayOrder = exerciseModel.DisplayOrder,
                    DefaultSets = exerciseModel.DefaultSets,
                    DefaultReps = exerciseModel.DefaultReps,
                    DefaultWeight = exerciseModel.DefaultWeight
                };

                dbContext.WorkoutExercises.Add(workoutExercise);
            }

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

            var workout = await dbContext.Workouts
                .FirstOrDefaultAsync(w => w.Id == id && w.OwnerUserId == currentUser.Id);

            if (workout == null)
            {
                return NotFound();
            }

            dbContext.Workouts.Remove(workout);
            await dbContext.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
