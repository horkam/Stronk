using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Web.Data;
using WorkoutTracker.Web.Models;

namespace WorkoutTracker.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class MuscleGroupsController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public MuscleGroupsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            var muscleGroups = await dbContext.WorkoutMuscleGroups
                .OrderBy(muscleGroup => muscleGroup.Name)
                .ToListAsync();

            return View(muscleGroups);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WorkoutMuscleGroup muscleGroup)
        {
            if (!ModelState.IsValid)
            {
                return View(muscleGroup);
            }

            dbContext.WorkoutMuscleGroups.Add(muscleGroup);
            await dbContext.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var muscleGroup = await dbContext.WorkoutMuscleGroups.FindAsync(id);
            if (muscleGroup == null)
            {
                return NotFound();
            }

            return View(muscleGroup);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WorkoutMuscleGroup muscleGroup)
        {
            if (id != muscleGroup.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(muscleGroup);
            }

            dbContext.Update(muscleGroup);
            await dbContext.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var muscleGroup = await dbContext.WorkoutMuscleGroups.FindAsync(id);
            if (muscleGroup == null)
            {
                return NotFound();
            }

            return View(muscleGroup);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var muscleGroup = await dbContext.WorkoutMuscleGroups.FindAsync(id);
            if (muscleGroup != null)
            {
                dbContext.WorkoutMuscleGroups.Remove(muscleGroup);
                await dbContext.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
