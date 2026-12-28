using FitZone.Web.Data;
using FitZone.Web.Models;
using FitZone.Web.Models.Api;
using FitZone.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitZone.Web.Controllers.Api;

// JSON API used by the FitZone mobile app for Member Management.
//   GET    api/members?search=&status=   list (same search/filter as the web page)
//   GET    api/members/5                 one member
//   GET    api/members/options           dropdown values for the mobile form
//   POST   api/members                   create
//   PUT    api/members/5                 update
//   DELETE api/members/5                 delete (also removes their check-ins and bookings)
[ApiController]
[Route("api/members")]
public class MembersApiController : ControllerBase
{
    private readonly FitZoneDbContext _context;
    public MembersApiController(FitZoneDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MemberDto>>> GetMembers(string? search, string? status)
    {
        var query = _context.Members.AsNoTracking();
        search = search?.Trim();
        if (!string.IsNullOrEmpty(search))
            query = query.Where(m => m.FullName.Contains(search)
                || m.Email.Contains(search)
                || m.PhoneNumber.Contains(search));
        if (!string.IsNullOrEmpty(status) && MemberRules.Statuses.Contains(status))
            query = query.Where(m => m.MembershipStatus == status);
        return await query.OrderBy(m => m.FullName).Select(MemberDto.Projection).ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MemberDto>> GetMember(int id)
    {
        var member = await FindDtoAsync(id);
        return member is null ? NotFound() : member;
    }

    [HttpGet("options")]
    public async Task<IActionResult> GetOptions()
    {
        var plans = await _context.MembershipPlans.AsNoTracking()
            .OrderBy(p => p.PlanName)
            .Select(p => new { p.MembershipPlanId, p.PlanName, p.DurationMonths, p.Price })
            .ToListAsync();
        return Ok(new { Genders = MemberRules.Genders, Statuses = MemberRules.Statuses, Plans = plans });
    }

    [HttpPost]
    public async Task<ActionResult<MemberDto>> CreateMember(MemberInputDto input)
    {
        var member = new Member();
        input.ApplyTo(member);
        await MemberRules.ValidateAsync(member, ModelState, _context);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        _context.Members.Add(member);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            return Problem("Unable to save the member. Please try again.");
        }
        return CreatedAtAction(nameof(GetMember), new { id = member.MemberId }, await FindDtoAsync(member.MemberId));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<MemberDto>> UpdateMember(int id, MemberInputDto input)
    {
        var member = await _context.Members.FindAsync(id);
        if (member is null) return NotFound();
        input.ApplyTo(member);
        await MemberRules.ValidateAsync(member, ModelState, _context);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException)
        {
            return Problem("Unable to update the member. Please try again.");
        }
        var updated = await FindDtoAsync(id);
        return updated is null ? NotFound() : updated;
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteMember(int id)
    {
        var member = await _context.Members.FindAsync(id);
        if (member is null) return NotFound();
        _context.Members.Remove(member);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException)
        {
            return Problem("Unable to delete this member. Please try again.");
        }
        return NoContent();
    }

    private Task<MemberDto?> FindDtoAsync(int id) =>
        _context.Members.AsNoTracking()
            .Where(m => m.MemberId == id)
            .Select(MemberDto.Projection)
            .FirstOrDefaultAsync();
}
