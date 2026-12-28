using FitZone.Web.Data;
using FitZone.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FitZone.Web.Controllers;

// Member 5: Class Management (CRUD)
public class TrainingClassesController : Controller
{
    private readonly FitZoneDbContext _context;
    public TrainingClassesController(FitZoneDbContext context) => _context = context;

    // A booking takes a slot unless it was cancelled
    public const string CancelledStatus = "Cancelled";

    [HttpGet]
    public async Task<IActionResult> Index(string? search, bool upcomingOnly = false)
    {
        var query = _context.TrainingClasses.AsNoTracking()
            .Include(c => c.Trainer)
            .Include(c => c.ClassBookings)
            .AsQueryable();
        search = search?.Trim();
        if (!string.IsNullOrEmpty(search))
            query = query.Where(c => c.ClassName.Contains(search) ||
                                     (c.Location != null && c.Location.Contains(search)) ||
                                     (c.Trainer != null && c.Trainer.FullName.Contains(search)));
        if (upcomingOnly)
            query = query.Where(c => c.ScheduleDateTime >= DateTime.Now);
        ViewData["Search"] = search;
        ViewData["UpcomingOnly"] = upcomingOnly;
        return View(await query.OrderBy(c => c.ScheduleDateTime).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var trainingClass = await _context.TrainingClasses.AsNoTracking()
            .Include(c => c.Trainer)
            .Include(c => c.ClassBookings!).ThenInclude(b => b.Member)
            .FirstOrDefaultAsync(c => c.TrainingClassId == id);
        return trainingClass is null ? NotFound() : View(trainingClass);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadTrainersAsync(null);
        var start = DateTime.Today.AddDays(1).AddHours(9);
        return View(new TrainingClass { ScheduleDateTime = start, DurationMinutes = 60, Capacity = 20 });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ClassName,Description,ScheduleDateTime,DurationMinutes,Capacity,Location,TrainerId")] TrainingClass trainingClass)
    {
        await ValidateClassAsync(trainingClass, isNew: true);
        if (!ModelState.IsValid)
        {
            await LoadTrainersAsync(trainingClass.TrainerId);
            return View(trainingClass);
        }
        _context.TrainingClasses.Add(trainingClass);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to save the class. Please try again.");
            await LoadTrainersAsync(trainingClass.TrainerId);
            return View(trainingClass);
        }
        TempData["Success"] = "Class created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var trainingClass = await _context.TrainingClasses.FindAsync(id);
        if (trainingClass is null) return NotFound();
        await LoadTrainersAsync(trainingClass.TrainerId);
        return View(trainingClass);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("TrainingClassId,ClassName,Description,ScheduleDateTime,DurationMinutes,Capacity,Location,TrainerId")] TrainingClass input)
    {
        if (id != input.TrainingClassId) return NotFound();
        var trainingClass = await _context.TrainingClasses.FindAsync(id);
        if (trainingClass is null) return NotFound();
        await ValidateClassAsync(input, isNew: false);
        if (!ModelState.IsValid)
        {
            await LoadTrainersAsync(input.TrainerId);
            return View(input);
        }
        trainingClass.ClassName = input.ClassName;
        trainingClass.Description = input.Description;
        trainingClass.ScheduleDateTime = input.ScheduleDateTime;
        trainingClass.DurationMinutes = input.DurationMinutes;
        trainingClass.Capacity = input.Capacity;
        trainingClass.Location = input.Location;
        trainingClass.TrainerId = input.TrainerId;
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to update the class. Please try again.");
            await LoadTrainersAsync(input.TrainerId);
            return View(input);
        }
        TempData["Success"] = "Class updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var trainingClass = await _context.TrainingClasses.AsNoTracking()
            .Include(c => c.Trainer).Include(c => c.ClassBookings)
            .FirstOrDefaultAsync(c => c.TrainingClassId == id);
        return trainingClass is null ? NotFound() : View(trainingClass);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var trainingClass = await _context.TrainingClasses
            .Include(c => c.Trainer).Include(c => c.ClassBookings)
            .FirstOrDefaultAsync(c => c.TrainingClassId == id);
        if (trainingClass is null) return NotFound();
        _context.TrainingClasses.Remove(trainingClass); // bookings are removed too (Cascade)
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to delete this class. Please try again.");
            return View("Delete", trainingClass);
        }
        TempData["Success"] = "Class deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadTrainersAsync(int? selectedId)
    {
        var trainers = await _context.Trainers.AsNoTracking().OrderBy(t => t.FullName)
            .Select(t => new { t.TrainerId, Label = t.FullName + " (" + t.Specialization + ")" })
            .ToListAsync();
        ViewBag.TrainerId = new SelectList(trainers, "TrainerId", "Label", selectedId);
    }

    private async Task ValidateClassAsync(TrainingClass c, bool isNew)
    {
        c.ClassName = (c.ClassName ?? string.Empty).Trim();
        c.Location = string.IsNullOrWhiteSpace(c.Location) ? null : c.Location.Trim();
        c.Description = string.IsNullOrWhiteSpace(c.Description) ? null : c.Description.Trim();

        if (string.IsNullOrWhiteSpace(c.ClassName))
            ModelState.AddModelError(nameof(c.ClassName), "Enter a class name.");

        if (isNew && c.ScheduleDateTime < DateTime.Now)
            ModelState.AddModelError(nameof(c.ScheduleDateTime), "A new class must be scheduled in the future.");

        if (c.TrainerId is int trainerId)
        {
            if (!await _context.Trainers.AnyAsync(t => t.TrainerId == trainerId))
                ModelState.AddModelError(nameof(c.TrainerId), "Choose a valid trainer.");
            else
            {
                // A trainer cannot teach two classes at the same time
                var start = c.ScheduleDateTime;
                var end = start.AddMinutes(c.DurationMinutes);
                var others = await _context.TrainingClasses.AsNoTracking()
                    .Where(x => x.TrainerId == trainerId && x.TrainingClassId != c.TrainingClassId)
                    .Where(x => x.ScheduleDateTime < end && x.ScheduleDateTime >= start.AddDays(-1))
                    .ToListAsync();
                var clash = others.FirstOrDefault(x => x.ScheduleDateTime.AddMinutes(x.DurationMinutes) > start);
                if (clash is not null)
                    ModelState.AddModelError(nameof(c.TrainerId),
                        $"This trainer already teaches \"{clash.ClassName}\" at {clash.ScheduleDateTime:dd MMM yyyy, h:mm tt}.");
            }
        }

        if (!isNew)
        {
            // Capacity cannot drop below the number of members already booked
            var taken = await _context.ClassBookings
                .CountAsync(b => b.TrainingClassId == c.TrainingClassId && b.Status != CancelledStatus);
            if (c.Capacity < taken)
                ModelState.AddModelError(nameof(c.Capacity), $"{taken} member(s) are already booked. Capacity cannot be lower than that.");
        }
    }
}
