using FitZone.Web.Data;
using FitZone.Web.Models;
using FitZone.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FitZone.Web.Controllers;

public class MembersController : Controller
{
    private readonly FitZoneDbContext _context;
    public MembersController(FitZoneDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? status)
    {
        var query = _context.Members.AsNoTracking().Include(m => m.MembershipPlan).AsQueryable();
        search = search?.Trim();
        if (!string.IsNullOrEmpty(search))
            query = query.Where(m => m.FullName.Contains(search)
                || m.Email.Contains(search)
                || m.PhoneNumber.Contains(search));
        if (!string.IsNullOrEmpty(status) && MemberRules.Statuses.Contains(status))
            query = query.Where(m => m.MembershipStatus == status);
        else
            status = null;
        ViewData["Search"] = search;
        ViewData["Status"] = status;
        return View(await query.OrderBy(m => m.FullName).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var member = await _context.Members.AsNoTracking()
            .Include(m => m.MembershipPlan)
            .Include(m => m.Attendances)
            .Include(m => m.ClassBookings)
            .AsSplitQuery()
            .FirstOrDefaultAsync(m => m.MemberId == id);
        return member is null ? NotFound() : View(member);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadPlansAsync(null);
        return View(new Member { JoinDate = DateTime.Today, MembershipStatus = "Active" });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FullName,Email,PhoneNumber,Gender,DateOfBirth,JoinDate,MembershipStatus,MembershipPlanId")] Member member)
    {
        await MemberRules.ValidateAsync(member, ModelState, _context);
        if (!ModelState.IsValid)
        {
            await LoadPlansAsync(member.MembershipPlanId);
            return View(member);
        }
        _context.Members.Add(member);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to save the member. Please try again.");
            await LoadPlansAsync(member.MembershipPlanId);
            return View(member);
        }
        TempData["Success"] = "Member registered successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var member = await _context.Members.FindAsync(id);
        if (member is null) return NotFound();
        await LoadPlansAsync(member.MembershipPlanId);
        return View(member);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("MemberId,FullName,Email,PhoneNumber,Gender,DateOfBirth,JoinDate,MembershipStatus,MembershipPlanId")] Member input)
    {
        if (id != input.MemberId) return NotFound();
        var member = await _context.Members.FindAsync(id);
        if (member is null) return NotFound();
        await MemberRules.ValidateAsync(input, ModelState, _context);
        if (!ModelState.IsValid)
        {
            await LoadPlansAsync(input.MembershipPlanId);
            return View(input);
        }
        member.FullName = input.FullName;
        member.Email = input.Email;
        member.PhoneNumber = input.PhoneNumber;
        member.Gender = input.Gender;
        member.DateOfBirth = input.DateOfBirth;
        member.JoinDate = input.JoinDate;
        member.MembershipStatus = input.MembershipStatus;
        member.MembershipPlanId = input.MembershipPlanId;
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to update the member. Please try again.");
            await LoadPlansAsync(input.MembershipPlanId);
            return View(input);
        }
        TempData["Success"] = "Member updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var member = await LoadForDeleteAsync(id);
        return member is null ? NotFound() : View(member);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var member = await _context.Members.FindAsync(id);
        if (member is null) return NotFound();
        _context.Members.Remove(member);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to delete this member. Please try again.");
            var view = await LoadForDeleteAsync(id);
            return view is null ? NotFound() : View("Delete", view);
        }
        TempData["Success"] = "Member deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private Task<Member?> LoadForDeleteAsync(int id) =>
        _context.Members.AsNoTracking()
            .Include(m => m.MembershipPlan)
            .Include(m => m.Attendances)
            .Include(m => m.ClassBookings)
            .AsSplitQuery()
            .FirstOrDefaultAsync(m => m.MemberId == id);

    private async Task LoadPlansAsync(int? selectedPlanId)
    {
        var plans = await _context.MembershipPlans.AsNoTracking().OrderBy(p => p.PlanName).ToListAsync();
        ViewData["MembershipPlanId"] = new SelectList(plans, nameof(MembershipPlan.MembershipPlanId), nameof(MembershipPlan.PlanName), selectedPlanId);
    }
}
