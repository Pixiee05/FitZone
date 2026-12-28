using FitZone.Web.Data;
using FitZone.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitZone.Web.Controllers;

public class MembershipPlansController : Controller
{
    private readonly FitZoneDbContext _context;
    public MembershipPlansController(FitZoneDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.MembershipPlans.AsNoTracking();
        search = search?.Trim();
        if (!string.IsNullOrEmpty(search))
            query = query.Where(p => p.PlanName.Contains(search));
        ViewData["Search"] = search;
        return View(await query.OrderBy(p => p.PlanName).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var plan = await _context.MembershipPlans.AsNoTracking().Include(p => p.Members)
            .FirstOrDefaultAsync(p => p.MembershipPlanId == id);
        return plan is null ? NotFound() : View(plan);
    }

    [HttpGet]
    public IActionResult Create() => View(new MembershipPlan { DurationMonths = 1 });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("PlanName,DurationMonths,Price,Description")] MembershipPlan plan)
    {
        ValidatePlan(plan);
        if (!ModelState.IsValid) return View(plan);
        _context.MembershipPlans.Add(plan);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to save the plan. Please try again.");
            return View(plan);
        }
        TempData["Success"] = "Membership plan created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var plan = await _context.MembershipPlans.FindAsync(id);
        return plan is null ? NotFound() : View(plan);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("MembershipPlanId,PlanName,DurationMonths,Price,Description")] MembershipPlan input)
    {
        if (id != input.MembershipPlanId) return NotFound();
        var plan = await _context.MembershipPlans.FindAsync(id);
        if (plan is null) return NotFound();
        ValidatePlan(input);
        if (!ModelState.IsValid) return View(input);
        plan.PlanName = input.PlanName;
        plan.DurationMonths = input.DurationMonths;
        plan.Price = input.Price;
        plan.Description = input.Description;
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to update the plan. Please try again.");
            return View(input);
        }
        TempData["Success"] = "Membership plan updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var plan = await _context.MembershipPlans.AsNoTracking().Include(p => p.Members)
            .FirstOrDefaultAsync(p => p.MembershipPlanId == id);
        return plan is null ? NotFound() : View(plan);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var plan = await _context.MembershipPlans.Include(p => p.Members)
            .FirstOrDefaultAsync(p => p.MembershipPlanId == id);
        if (plan is null) return NotFound();
        _context.MembershipPlans.Remove(plan);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Unable to delete this plan. Please try again.");
            return View("Delete", plan);
        }
        TempData["Success"] = "Membership plan deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private void ValidatePlan(MembershipPlan plan)
    {
        plan.PlanName = (plan.PlanName ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(plan.PlanName))
            ModelState.AddModelError(nameof(plan.PlanName), "Enter a plan name.");
        if (plan.Price < 0m || plan.Price > 10000m)
            ModelState.AddModelError(nameof(plan.Price), "Price must be between RM 0 and RM 10,000.");
        if (decimal.Round(plan.Price, 2) != plan.Price)
            ModelState.AddModelError(nameof(plan.Price), "Use no more than two decimal places.");
    }
}
