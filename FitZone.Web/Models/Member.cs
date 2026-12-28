using System.ComponentModel.DataAnnotations;

namespace FitZone.Web.Models;

public class Member
{
    public int MemberId { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, Phone]
    [Display(Name = "Phone Number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(10)]
    public string? Gender { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateTime? DateOfBirth { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Join Date")]
    public DateTime JoinDate { get; set; } = DateTime.Today;

    [Required, StringLength(20)]
    [Display(Name = "Status")]
    public string MembershipStatus { get; set; } = "Active";

    // Foreign key: a member may have no plan (e.g. if the plan is deleted)
    [Display(Name = "Membership Plan")]
    public int? MembershipPlanId { get; set; }
    public MembershipPlan? MembershipPlan { get; set; }

    public ICollection<Attendance>? Attendances { get; set; }
    public ICollection<ClassBooking>? ClassBookings { get; set; }
}