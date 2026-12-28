using System.Linq.Expressions;

namespace FitZone.Web.Models.Api;

// What the API sends back for one member. Flat on purpose: no navigation properties,
// so the JSON has no loops (Member -> MembershipPlan -> Members -> ...).
public class MemberDto
{
    public int MemberId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Gender { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public DateTime JoinDate { get; set; }
    public string MembershipStatus { get; set; } = string.Empty;
    public int? MembershipPlanId { get; set; }
    public string? MembershipPlanName { get; set; }
    public int AttendanceCount { get; set; }
    public int ClassBookingCount { get; set; }

    // Used inside EF queries (.Select(MemberDto.Projection)) so only the needed columns are read.
    public static readonly Expression<Func<Member, MemberDto>> Projection = m => new MemberDto
    {
        MemberId = m.MemberId,
        FullName = m.FullName,
        Email = m.Email,
        PhoneNumber = m.PhoneNumber,
        Gender = m.Gender,
        DateOfBirth = m.DateOfBirth,
        JoinDate = m.JoinDate,
        MembershipStatus = m.MembershipStatus,
        MembershipPlanId = m.MembershipPlanId,
        MembershipPlanName = m.MembershipPlan != null ? m.MembershipPlan.PlanName : null,
        AttendanceCount = m.Attendances!.Count(),
        ClassBookingCount = m.ClassBookings!.Count()
    };
}
