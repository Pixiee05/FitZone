using FitZone.Web.Data;
using FitZone.Web.Models;
using FitZone.Web.Models.Api;
using FitZone.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitZone.Web.Controllers.Api;

// JSON API used by the FitZone mobile app for Class Booking.
//   GET    api/classbookings?search=&status=&memberId=   list (newest first)
//   GET    api/classbookings/5                           one booking
//   GET    api/classbookings/options                     members, upcoming classes (with slots left) and statuses
//   POST   api/classbookings                             create (status is always "Booked")
//   PUT    api/classbookings/5                           update member, class or status
//   POST   api/classbookings/5/cancel                    quick cancel (frees the slot)
//   DELETE api/classbookings/5                           delete
[ApiController]
[Route("api/classbookings")]
public class ClassBookingsApiController : ControllerBase
{
    private readonly FitZoneDbContext _context;
    public ClassBookingsApiController(FitZoneDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClassBookingDto>>> GetBookings(string? search, string? status, int? memberId)
    {
        var query = _context.ClassBookings.AsNoTracking();
        search = search?.Trim();
        if (!string.IsNullOrEmpty(search))
            query = query.Where(b => (b.Member != null && b.Member.FullName.Contains(search)) ||
                                     (b.TrainingClass != null && b.TrainingClass.ClassName.Contains(search)));
        if (!string.IsNullOrEmpty(status) && ClassBookingRules.Statuses.Contains(status))
            query = query.Where(b => b.Status == status);
        if (memberId is int id)
            query = query.Where(b => b.MemberId == id);
        return await query.OrderByDescending(b => b.BookingDate).Select(ClassBookingDto.Projection).ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClassBookingDto>> GetBooking(int id)
    {
        var booking = await FindDtoAsync(id);
        return booking is null ? NotFound() : booking;
    }

    [HttpGet("options")]
    public async Task<IActionResult> GetOptions()
    {
        var members = await _context.Members.AsNoTracking()
            .OrderBy(m => m.FullName)
            .Select(m => new { m.MemberId, m.FullName, m.MembershipStatus })
            .ToListAsync();
        var now = DateTime.Now;
        var classes = await _context.TrainingClasses.AsNoTracking()
            .Where(c => c.ScheduleDateTime >= now)
            .OrderBy(c => c.ScheduleDateTime)
            .Select(TrainingClassDto.Projection)
            .ToListAsync();
        return Ok(new { Statuses = ClassBookingRules.Statuses, Members = members, Classes = classes });
    }

    [HttpPost]
    public async Task<ActionResult<ClassBookingDto>> CreateBooking(ClassBookingInputDto input)
    {
        var booking = new ClassBooking
        {
            MemberId = input.MemberId,
            TrainingClassId = input.TrainingClassId,
            Status = ClassBookingRules.Booked,
            BookingDate = DateTime.Now
        };
        await ClassBookingRules.ValidateAsync(booking, isNew: true, ModelState, _context);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        _context.ClassBookings.Add(booking);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            return Problem("Unable to save the booking. Please try again.");
        }
        return CreatedAtAction(nameof(GetBooking), new { id = booking.ClassBookingId }, await FindDtoAsync(booking.ClassBookingId));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ClassBookingDto>> UpdateBooking(int id, ClassBookingInputDto input)
    {
        var booking = await _context.ClassBookings.FindAsync(id);
        if (booking is null) return NotFound();

        // Check the new values first, then copy them onto the saved booking
        var candidate = new ClassBooking
        {
            ClassBookingId = id,
            MemberId = input.MemberId,
            TrainingClassId = input.TrainingClassId,
            Status = string.IsNullOrWhiteSpace(input.Status) ? booking.Status : input.Status,
            BookingDate = booking.BookingDate
        };
        await ClassBookingRules.ValidateAsync(candidate, isNew: false, ModelState, _context);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        booking.MemberId = candidate.MemberId;
        booking.TrainingClassId = candidate.TrainingClassId;
        booking.Status = candidate.Status;
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException)
        {
            return Problem("Unable to update the booking. Please try again.");
        }
        var updated = await FindDtoAsync(id);
        return updated is null ? NotFound() : updated;
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<ActionResult<ClassBookingDto>> CancelBooking(int id)
    {
        var booking = await _context.ClassBookings.FindAsync(id);
        if (booking is null) return NotFound();
        if (booking.Status != ClassBookingRules.Cancelled)
        {
            booking.Status = ClassBookingRules.Cancelled;
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateException)
            {
                return Problem("Unable to cancel the booking. Please try again.");
            }
        }
        var updated = await FindDtoAsync(id);
        return updated is null ? NotFound() : updated;
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        var booking = await _context.ClassBookings.FindAsync(id);
        if (booking is null) return NotFound();
        _context.ClassBookings.Remove(booking);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException)
        {
            return Problem("Unable to delete this booking. Please try again.");
        }
        return NoContent();
    }

    private Task<ClassBookingDto?> FindDtoAsync(int id) =>
        _context.ClassBookings.AsNoTracking()
            .Where(b => b.ClassBookingId == id)
            .Select(ClassBookingDto.Projection)
            .FirstOrDefaultAsync();
}