using FitZone.Web.Data;
using FitZone.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FitZone.Web.Controllers;

public class AttendancesController : Controller
{
    private readonly FitZoneDbContext _context;
    public AttendancesController(FitZoneDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> Index(string? search, DateTime? date, string? status)
    {
        var query = _context.Attendances.AsNoTracking().Include(a => a.Member).AsQueryable();

        search = search?.Trim();
        if (!string.IsNullOrEmpty(search))
            query = query.Where(a => a.Member != null && a.Member.FullName.Contains(search));

        if (date.HasValue)
        {
            var start = date.Value.Date;
            var end = start.AddDays(1);
            query = query.Where(a => a.CheckInTime >= start && a.CheckInTime < end);
        }

        if (status == "in") query = query.Where(a => a.CheckOutTime == null);
        else if (status == "out") query = query.Where(a => a.CheckOutTime != null);

        var todayStart = DateTime.Today;
        var todayEnd = todayStart.AddDays(1);
        ViewData["InGymNow"] = await _context.Attendances.CountAsync(a => a.CheckOutTime == null);
        ViewData["TodayCount"] = await _context.Attendances.CountAsync(a => a.CheckInTime >= todayStart && a.CheckInTime < todayEnd);
        ViewData["Search"] = search;
        ViewData["Date"] = date?.ToString("yyyy-MM-dd");
        ViewData["Status"] = status;

        return View(await query.OrderByDescending(a => a.CheckInTime).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var attendance = await _context.Attendances.AsNoTracking().Include(a => a.Member)
            .FirstOrDefaultAsync(a => a.AttendanceId == id);
        return attendance is null ? NotFound() : View(attendance);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadMembersAsync(null);
        return View(new Attendance { CheckInTime = TrimSeconds(DateTime.Now) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MemberId,CheckInTime,CheckOutTime")] Attendance attendance)
    {
        await ValidateAttendanceAsync(attendance, null);
        if (!ModelState.IsValid)
        {
            await LoadMembersAsync(attendance.MemberId);
            return View(attendance);
        }

        _context.Attendances.Add(attendance);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to save the check-in. Please try again.");
            await LoadMembersAsync(attendance.MemberId);
            return View(attendance);
        }
        TempData["Success"] = "Check-in recorded successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var attendance = await _context.Attendances.FindAsync(id);
        if (attendance is null) return NotFound();
        await LoadMembersAsync(attendance.MemberId);
        return View(attendance);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("AttendanceId,MemberId,CheckInTime,CheckOutTime")] Attendance input)
    {
        if (id != input.AttendanceId) return NotFound();
        var attendance = await _context.Attendances.FindAsync(id);
        if (attendance is null) return NotFound();

        await ValidateAttendanceAsync(input, id);
        if (!ModelState.IsValid)
        {
            await LoadMembersAsync(input.MemberId);
            return View(input);
        }

        attendance.MemberId = input.MemberId;
        attendance.CheckInTime = input.CheckInTime;
        attendance.CheckOutTime = input.CheckOutTime;
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to update the record. Please try again.");
            await LoadMembersAsync(input.MemberId);
            return View(input);
        }
        TempData["Success"] = "Attendance record updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    // Quick check-out button on the Index page
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckOut(int id)
    {
        var attendance = await _context.Attendances.Include(a => a.Member)
            .FirstOrDefaultAsync(a => a.AttendanceId == id);
        if (attendance is null) return NotFound();

        if (attendance.CheckOutTime is null)
        {
            attendance.CheckOutTime = DateTime.Now;
            await _context.SaveChangesAsync();
            TempData["Success"] = $"{attendance.Member?.FullName ?? "Member"} checked out successfully.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var attendance = await _context.Attendances.AsNoTracking().Include(a => a.Member)
            .FirstOrDefaultAsync(a => a.AttendanceId == id);
        return attendance is null ? NotFound() : View(attendance);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var attendance = await _context.Attendances.Include(a => a.Member)
            .FirstOrDefaultAsync(a => a.AttendanceId == id);
        if (attendance is null) return NotFound();

        _context.Attendances.Remove(attendance);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to delete this record. Please try again.");
            return View("Delete", attendance);
        }
        TempData["Success"] = "Attendance record deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadMembersAsync(int? selectedId)
    {
        var members = await _context.Members.AsNoTracking()
            .OrderBy(m => m.FullName)
            .Select(m => new { m.MemberId, Label = m.FullName + " (" + m.Email + ")" })
            .ToListAsync();
        ViewData["MemberList"] = new SelectList(members, "MemberId", "Label", selectedId);
    }

    private async Task ValidateAttendanceAsync(Attendance a, int? excludeId)
    {
        if (!await _context.Members.AnyAsync(m => m.MemberId == a.MemberId))
            ModelState.AddModelError(nameof(a.MemberId), "Select a valid member.");

        if (a.CheckInTime > DateTime.Now.AddMinutes(5))
            ModelState.AddModelError(nameof(a.CheckInTime), "Check-in time cannot be in the future.");

        if (a.CheckOutTime.HasValue && a.CheckOutTime.Value < a.CheckInTime)
            ModelState.AddModelError(nameof(a.CheckOutTime), "Check-out time must be after check-in time.");

        if (a.CheckOutTime.HasValue && a.CheckOutTime.Value > DateTime.Now.AddMinutes(5))
            ModelState.AddModelError(nameof(a.CheckOutTime), "Check-out time cannot be in the future. Leave it empty if the member is still in the gym.");

        // A member can only have one open check-in at a time
        if (a.CheckOutTime is null)
        {
            var alreadyIn = await _context.Attendances.AnyAsync(x =>
                x.MemberId == a.MemberId && x.CheckOutTime == null &&
                (excludeId == null || x.AttendanceId != excludeId));
            if (alreadyIn)
                ModelState.AddModelError(nameof(a.MemberId), "This member is already checked in. Check them out first.");
        }
    }

    private static DateTime TrimSeconds(DateTime dt) =>
        new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, 0);
}