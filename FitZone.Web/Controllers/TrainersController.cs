using FitZone.Web.Data;
using FitZone.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitZone.Web.Controllers;

// Member 5: Trainer Management (CRUD)
public class TrainersController : Controller
{
    private readonly FitZoneDbContext _context;
    public TrainersController(FitZoneDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Trainers.AsNoTracking().Include(t => t.TrainingClasses).AsQueryable();
        search = search?.Trim();
        if (!string.IsNullOrEmpty(search))
            query = query.Where(t => t.FullName.Contains(search) || t.Specialization.Contains(search));
        ViewData["Search"] = search;
        return View(await query.OrderBy(t => t.FullName).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var trainer = await _context.Trainers.AsNoTracking()
            .Include(t => t.TrainingClasses!).ThenInclude(c => c.ClassBookings)
            .FirstOrDefaultAsync(t => t.TrainerId == id);
        return trainer is null ? NotFound() : View(trainer);
    }

    [HttpGet]
    public IActionResult Create() => View(new Trainer());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FullName,Email,PhoneNumber,Specialization")] Trainer trainer)
    {
        await ValidateTrainerAsync(trainer);
        if (!ModelState.IsValid) return View(trainer);
        _context.Trainers.Add(trainer);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to save the trainer. Please try again.");
            return View(trainer);
        }
        TempData["Success"] = "Trainer added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var trainer = await _context.Trainers.FindAsync(id);
        return trainer is null ? NotFound() : View(trainer);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("TrainerId,FullName,Email,PhoneNumber,Specialization")] Trainer input)
    {
        if (id != input.TrainerId) return NotFound();
        var trainer = await _context.Trainers.FindAsync(id);
        if (trainer is null) return NotFound();
        await ValidateTrainerAsync(input);
        if (!ModelState.IsValid) return View(input);
        trainer.FullName = input.FullName;
        trainer.Email = input.Email;
        trainer.PhoneNumber = input.PhoneNumber;
        trainer.Specialization = input.Specialization;
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to update the trainer. Please try again.");
            return View(input);
        }
        TempData["Success"] = "Trainer updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var trainer = await _context.Trainers.AsNoTracking().Include(t => t.TrainingClasses)
            .FirstOrDefaultAsync(t => t.TrainerId == id);
        return trainer is null ? NotFound() : View(trainer);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var trainer = await _context.Trainers.Include(t => t.TrainingClasses)
            .FirstOrDefaultAsync(t => t.TrainerId == id);
        if (trainer is null) return NotFound();
        _context.Trainers.Remove(trainer); // classes stay, trainer becomes unassigned (SetNull)
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to delete this trainer. Please try again.");
            return View("Delete", trainer);
        }
        TempData["Success"] = "Trainer deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateTrainerAsync(Trainer trainer)
    {
        trainer.FullName = (trainer.FullName ?? string.Empty).Trim();
        trainer.Email = (trainer.Email ?? string.Empty).Trim();
        trainer.PhoneNumber = (trainer.PhoneNumber ?? string.Empty).Trim();
        trainer.Specialization = (trainer.Specialization ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(trainer.FullName))
            ModelState.AddModelError(nameof(trainer.FullName), "Enter the trainer's full name.");
        if (string.IsNullOrWhiteSpace(trainer.Specialization))
            ModelState.AddModelError(nameof(trainer.Specialization), "Enter a specialization.");

        // Two trainers cannot share the same email
        if (!string.IsNullOrEmpty(trainer.Email) &&
            await _context.Trainers.AnyAsync(t => t.Email == trainer.Email && t.TrainerId != trainer.TrainerId))
            ModelState.AddModelError(nameof(trainer.Email), "Another trainer already uses this email.");
    }
}
