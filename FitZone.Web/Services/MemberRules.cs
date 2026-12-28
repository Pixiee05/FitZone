using FitZone.Web.Data;
using FitZone.Web.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace FitZone.Web.Services;

// Member rules shared by the web pages (MembersController) and the mobile API (MembersApiController),
// so both validate a member in exactly the same way.
public static class MemberRules
{
    public static readonly string[] Genders = { "Male", "Female" };
    public static readonly string[] Statuses = { "Active", "Inactive", "Suspended" };

    public static async Task ValidateAsync(Member member, ModelStateDictionary modelState, FitZoneDbContext context)
    {
        member.FullName = (member.FullName ?? string.Empty).Trim();
        member.Email = (member.Email ?? string.Empty).Trim();
        member.PhoneNumber = (member.PhoneNumber ?? string.Empty).Trim();
        member.Gender = string.IsNullOrWhiteSpace(member.Gender) ? null : member.Gender.Trim();

        if (string.IsNullOrWhiteSpace(member.FullName))
            modelState.AddModelError(nameof(member.FullName), "Enter the member's full name.");
        if (member.Email.Length > 100)
            modelState.AddModelError(nameof(member.Email), "Email must be 100 characters or fewer.");
        if (member.PhoneNumber.Length > 20)
            modelState.AddModelError(nameof(member.PhoneNumber), "Phone number must be 20 characters or fewer.");

        if (!string.IsNullOrEmpty(member.Email)
            && await context.Members.AnyAsync(m => m.Email == member.Email && m.MemberId != member.MemberId))
            modelState.AddModelError(nameof(member.Email), "Another member already uses this email.");

        if (member.Gender is not null && !Genders.Contains(member.Gender))
            modelState.AddModelError(nameof(member.Gender), "Choose a valid gender.");
        if (!Statuses.Contains(member.MembershipStatus))
            modelState.AddModelError(nameof(member.MembershipStatus), "Choose a valid status.");

        if (member.DateOfBirth is DateTime dob)
        {
            if (dob.Date >= DateTime.Today)
                modelState.AddModelError(nameof(member.DateOfBirth), "Date of birth must be in the past.");
            else if (dob.Date < DateTime.Today.AddYears(-100))
                modelState.AddModelError(nameof(member.DateOfBirth), "Enter a realistic date of birth.");
            else if (member.JoinDate.Date < dob.Date)
                modelState.AddModelError(nameof(member.JoinDate), "Join date cannot be before the date of birth.");
        }
        if (member.JoinDate.Date > DateTime.Today)
            modelState.AddModelError(nameof(member.JoinDate), "Join date cannot be in the future.");

        if (member.MembershipPlanId is int planId
            && !await context.MembershipPlans.AnyAsync(p => p.MembershipPlanId == planId))
            modelState.AddModelError(nameof(member.MembershipPlanId), "Choose a valid membership plan.");
    }
}
