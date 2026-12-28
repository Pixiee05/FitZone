using FitZone.Web.Data;
using FitZone.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FitZone.Web.Controllers;

// Member 5: Class Booking (CRUD)
public class ClassBookingsController : Controller
{
    private readonly FitZoneDbContext _context;
    public ClassBookingsController(FitZoneDbContext context) => _context = context;

    public static readonly string[] Statuses = { "Booked", "Attended", "Cancelled" };
    private const string Cancelled = "Cancelled";

    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? status)
    {
        var query = _context.ClassBookings.AsNoTracking()
            .Include(b => b.Member)
            .Include(b => b.TrainingClass)
            .AsQueryable();
        search = search?.Trim();
        if (!string.IsNullOrEmpty(search))
            query = query.Where(b => (b.Member != null && b.Member.FullName.Contains(search)) ||
                                     (b.TrainingClass != null && b.TrainingClass.ClassName.Contains(search)));
        if (!string.IsNullOrEmpty(status) && Statuses.Contains(status))
            query = query.Where(b => b.Status == status);
        ViewData["Search"] = search;
        ViewData["Status"] = status;
        return View(await query.OrderByDescending(b => b.BookingDate).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var booking = await LoadBookingAsync(id);
        return booking is null ? NotFound() : View(booking);
    }

    // classId is optional so the class Details page can link straight to "Book this class"
    [HttpGet]
    public async Task<IActionResult> Create(int? classId)
    {
        var booking = new ClassBooking { Status = "Booked" };
        if (classId is int id) booking.TrainingClassId = id;
        await LoadListsAsync(booking, onlyUpcoming: true);
        return View(booking);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MemberId,TrainingClassId")] ClassBooking booking)
    {
        booking.Status = "Booked";
        booking.BookingDate = DateTime.Now;
        await ValidateBookingAsync(booking, isNew: true);
        if (!ModelState.IsValid)
        {
            await LoadListsAsync(booking, onlyUpcoming: true);
            return View(booking);
        }
        _context.ClassBookings.Add(booking);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to save the booking. Please try again.");
            await LoadListsAsync(booking, onlyUpcoming: true);
            return View(booking);
        }
        TempData["Success"] = "Class booked successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var booking = await _context.ClassBookings.FindAsync(id);
        if (booking is null) return NotFound();
        await LoadListsAsync(booking, onlyUpcoming: false);
        return View(booking);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ClassBookingId,MemberId,TrainingClassId,Status")] ClassBooking input)
    {
        if (id != input.ClassBookingId) return NotFound();
        var booking = await _context.ClassBookings.FindAsync(id);
        if (booking is null) return NotFound();
        input.BookingDate = booking.BookingDate;
        await ValidateBookingAsync(input, isNew: false);
        if (!ModelState.IsValid)
        {
            await LoadListsAsync(input, onlyUpcoming: false);
            return View(input);
        }
        booking.MemberId = input.MemberId;
        booking.TrainingClassId = input.TrainingClassId;
        booking.Status = input.Status;
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to update the booking. Please try again.");
            await LoadListsAsync(input, onlyUpcoming: false);
            return View(input);
        }
        TempData["Success"] = "Booking updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var booking = await LoadBookingAsync(id);
        return booking is null ? NotFound() : View(booking);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var booking = await _context.ClassBookings.FindAsync(id);
        if (booking is null) return NotFound();
        _context.ClassBookings.Remove(booking);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to delete this booking. Please try again.");
            return View("Delete", await LoadBookingAsync(id));
        }
        TempData["Success"] = "Booking deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private Task<ClassBooking?> LoadBookingAsync(int id) =>
        _context.ClassBookings.AsNoTracking()
            .Include(b => b.Member)
            .Include(b => b.TrainingClass!).ThenInclude(c => c.Trainer)
            .FirstOrDefaultAsync(b => b.ClassBookingId == id);

    private async Task LoadListsAsync(ClassBooking booking, bool onlyUpcoming)
    {
        var members = await _context.Members.AsNoTracking().OrderBy(m => m.FullName)
            .Select(m => new { m.MemberId, Label = m.FullName + " (" + m.Email + ")" })
            .ToListAsync();
        ViewBag.MemberId = new SelectList(members, "MemberId", "Label", booking.MemberId);

        var classQuery = _context.TrainingClasses.AsNoTracking().Include(c => c.ClassBookings).AsQueryable();
        if (onlyUpcoming)
            classQuery = classQuery.Where(c => c.ScheduleDateTime >= DateTime.Now || c.TrainingClassId == booking.TrainingClassId);
        var classes = (await classQuery.OrderBy(c => c.ScheduleDateTime).ToListAsync())
            .Select(c =>
            {
                var left = c.Capacity - (c.ClassBookings?.Count(b => b.Status != Cancelled) ?? 0);
                return new
                {
                    c.TrainingClassId,
                    Label = $"{c.ClassName} - {c.ScheduleDateTime:dd MMM, h:mm tt} ({(left > 0 ? left + " slot(s) left" : "FULL")})"
                };
            });
        ViewBag.TrainingClassId = new SelectList(classes, "TrainingClassId", "Label", booking.TrainingClassId);
        ViewBag.Statuses = new SelectList(Statuses, booking.Status);
    }

    private async Task ValidateBookingAsync(ClassBooking b, bool isNew)
    {
        if (!Statuses.Contains(b.Status))
            ModelState.AddModelError(nameof(b.Status), "Choose a valid status.");

        if (!await _context.Members.AnyAsync(m => m.MemberId == b.MemberId))
            ModelState.AddModelError(nameof(b.MemberId), "Choose a member.");

        var trainingClass = await _context.TrainingClasses.AsNoTracking()
            .FirstOrDefaultAsync(c => c.TrainingClassId == b.TrainingClassId);
        if (trainingClass is null)
        {
            ModelState.AddModelError(nameof(b.TrainingClassId), "Choose a class.");
            return;
        }

        if (isNew && trainingClass.ScheduleDateTime < DateTime.Now)
            ModelState.AddModelError(nameof(b.TrainingClassId), "This class has already started. Choose an upcoming class.");

        if (b.Status == Cancelled) return; // a cancelled booking does not use a slot

        // Same member cannot hold two active bookings for one class
        var duplicate = await _context.ClassBookings.AnyAsync(x =>
            x.MemberId == b.MemberId && x.TrainingClassId == b.TrainingClassId &&
            x.Status != Cancelled && x.ClassBookingId != b.ClassBookingId);
        if (duplicate)
            ModelState.AddModelError(nameof(b.MemberId), "This member has already booked this class.");

        // Capacity check: class must still have a free slot
        var taken = await _context.ClassBookings.CountAsync(x =>
            x.TrainingClassId == b.TrainingClassId && x.Status != Cancelled && x.ClassBookingId != b.ClassBookingId);
        if (taken >= trainingClass.Capacity)
            ModelState.AddModelError(nameof(b.TrainingClassId),
                $"\"{trainingClass.ClassName}\" is full ({trainingClass.Capacity}/{trainingClass.Capacity}). Choose another class.");
    }
}
