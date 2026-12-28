using FitZone.Web.Data;
using FitZone.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitZone.Web.Controllers.Api;

[ApiController]
[Route("api/attendances")]
public class AttendancesApiController : ControllerBase
{
    private readonly FitZoneDbContext _context;
    public AttendancesApiController(FitZoneDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AttendanceDto>>> GetAll() =>
        await _context.Attendances.AsNoTracking()
            .OrderByDescending(a => a.CheckInTime)
            .Select(a => new AttendanceDto(a.AttendanceId, a.MemberId,
                a.Member != null ? a.Member.FullName : null, a.CheckInTime, a.CheckOutTime))
            .ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AttendanceDto>> Get(int id)
    {
        var a = await _context.Attendances.AsNoTracking().Include(x => x.Member)
            .FirstOrDefaultAsync(x => x.AttendanceId == id);
        return a is null ? NotFound() : ToDto(a);
    }

    [HttpPost]
    public async Task<ActionResult<AttendanceDto>> Create(AttendanceInput input)
    {
        var error = await ValidateAsync(input, null);
        if (error != null) return BadRequest(error);

        var a = new Attendance { MemberId = input.MemberId, CheckInTime = input.CheckInTime, CheckOutTime = input.CheckOutTime };
        _context.Attendances.Add(a);
        await _context.SaveChangesAsync();
        await _context.Entry(a).Reference(x => x.Member).LoadAsync();
        return CreatedAtAction(nameof(Get), new { id = a.AttendanceId }, ToDto(a));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AttendanceInput input)
    {
        var a = await _context.Attendances.FindAsync(id);
        if (a is null) return NotFound();
        var error = await ValidateAsync(input, id);
        if (error != null) return BadRequest(error);

        a.MemberId = input.MemberId;
        a.CheckInTime = input.CheckInTime;
        a.CheckOutTime = input.CheckOutTime;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:int}/checkout")]
    public async Task<IActionResult> CheckOut(int id)
    {
        var a = await _context.Attendances.FindAsync(id);
        if (a is null) return NotFound();
        if (a.CheckOutTime is null)
        {
            a.CheckOutTime = DateTime.Now;
            await _context.SaveChangesAsync();
        }
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var a = await _context.Attendances.FindAsync(id);
        if (a is null) return NotFound();
        _context.Attendances.Remove(a);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private async Task<string?> ValidateAsync(AttendanceInput input, int? excludeId)
    {
        if (!await _context.Members.AnyAsync(m => m.MemberId == input.MemberId))
            return "Select a valid member.";
        if (input.CheckOutTime.HasValue && input.CheckOutTime.Value < input.CheckInTime)
            return "Check-out time must be after check-in time.";
        if (input.CheckOutTime.HasValue && input.CheckOutTime.Value > DateTime.Now.AddMinutes(5))
            return "Check-out time cannot be in the future.";
        if (input.CheckOutTime is null && await _context.Attendances.AnyAsync(x =>
                x.MemberId == input.MemberId && x.CheckOutTime == null &&
                (excludeId == null || x.AttendanceId != excludeId)))
            return "This member is already checked in.";
        return null;
    }

    private static AttendanceDto ToDto(Attendance a) =>
        new(a.AttendanceId, a.MemberId, a.Member?.FullName, a.CheckInTime, a.CheckOutTime);
}

public record AttendanceDto(int AttendanceId, int MemberId, string? MemberName, DateTime CheckInTime, DateTime? CheckOutTime);
public record AttendanceInput(int MemberId, DateTime CheckInTime, DateTime? CheckOutTime);