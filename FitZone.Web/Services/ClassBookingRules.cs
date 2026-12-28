using FitZone.Web.Data;
using FitZone.Web.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace FitZone.Web.Services;

// Class booking rules used by the mobile API (ClassBookingsApiController).
// They match the rules in the web page (ClassBookingsController), so a booking
// made from the phone is checked exactly like one made on the website.
public static class ClassBookingRules
{
    public const string Booked = "Booked";
    public const string Attended = "Attended";
    public const string Cancelled = "Cancelled";
    public static readonly string[] Statuses = { Booked, Attended, Cancelled };

    public static async Task ValidateAsync(ClassBooking booking, bool isNew, ModelStateDictionary modelState, FitZoneDbContext context)
    {
        booking.Status = (booking.Status ?? string.Empty).Trim();
        if (!Statuses.Contains(booking.Status))
            modelState.AddModelError(nameof(booking.Status), "Choose a valid status: Booked, Attended or Cancelled.");

        if (!await context.Members.AnyAsync(m => m.MemberId == booking.MemberId))
            modelState.AddModelError(nameof(booking.MemberId), "Choose a valid member.");

        var trainingClass = await context.TrainingClasses.AsNoTracking()
            .FirstOrDefaultAsync(c => c.TrainingClassId == booking.TrainingClassId);
        if (trainingClass is null)
        {
            modelState.AddModelError(nameof(booking.TrainingClassId), "Choose a valid class.");
            return;
        }

        if (isNew && trainingClass.ScheduleDateTime < DateTime.Now)
            modelState.AddModelError(nameof(booking.TrainingClassId), "This class has already started. Choose an upcoming class.");

        // A cancelled booking does not use a slot, so the checks below do not apply
        if (booking.Status == Cancelled) return;

        // The same member cannot hold two active bookings for one class
        var duplicate = await context.ClassBookings.AnyAsync(x =>
            x.MemberId == booking.MemberId && x.TrainingClassId == booking.TrainingClassId &&
            x.Status != Cancelled && x.ClassBookingId != booking.ClassBookingId);
        if (duplicate)
            modelState.AddModelError(nameof(booking.MemberId), "This member has already booked this class.");

        // The class must still have a free slot
        var taken = await context.ClassBookings.CountAsync(x =>
            x.TrainingClassId == booking.TrainingClassId && x.Status != Cancelled &&
            x.ClassBookingId != booking.ClassBookingId);
        if (taken >= trainingClass.Capacity)
            modelState.AddModelError(nameof(booking.TrainingClassId),
                $"\"{trainingClass.ClassName}\" is full ({trainingClass.Capacity}/{trainingClass.Capacity}). Choose another class.");
    }
}