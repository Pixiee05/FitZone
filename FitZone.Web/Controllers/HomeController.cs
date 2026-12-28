using System.Diagnostics;
using FitZone.Web.Data;
using FitZone.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitZone.Web.Controllers;

public class HomeController : Controller
{
    private readonly FitZoneDbContext _context;
    public HomeController(FitZoneDbContext context) => _context = context;

    // Dashboard: today's numbers, upcoming classes, recent check-ins and peak hours
    public async Task<IActionResult> Index()
    {
        var now = DateTime.Now;
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var since = today.AddDays(-29);

        var model = new DashboardViewModel
        {
            TotalMembers = await _context.Members.CountAsync(),
            ActiveMembers = await _context.Members.CountAsync(m => m.MembershipStatus == "Active"),
            InGymNow = await _context.Attendances.CountAsync(a => a.CheckOutTime == null),
            CheckInsToday = await _context.Attendances.CountAsync(a => a.CheckInTime >= today && a.CheckInTime < tomorrow),
            MembershipPlanCount = await _context.MembershipPlans.CountAsync(),
            TrainerCount = await _context.Trainers.CountAsync(),
            UpcomingClassCount = await _context.TrainingClasses.CountAsync(c => c.ScheduleDateTime >= now),
            ActiveBookingCount = await _context.ClassBookings.CountAsync(b =>
                b.Status == "Booked" && b.TrainingClass != null && b.TrainingClass.ScheduleDateTime >= now),
            UpcomingClasses = await _context.TrainingClasses.AsNoTracking()
                .Include(c => c.Trainer)
                .Include(c => c.ClassBookings)
                .Where(c => c.ScheduleDateTime >= now)
                .OrderBy(c => c.ScheduleDateTime)
                .Take(5)
                .ToListAsync(),
            RecentCheckIns = await _context.Attendances.AsNoTracking()
                .Include(a => a.Member)
                .OrderByDescending(a => a.CheckInTime)
                .Take(5)
                .ToListAsync()
        };

        // Peak hours: count check-ins per hour of the day over the last 30 days
        var hours = await _context.Attendances
            .Where(a => a.CheckInTime >= since)
            .Select(a => a.CheckInTime.Hour)
            .ToListAsync();
        foreach (var hour in hours)
            model.CheckInsByHour[hour]++;

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}