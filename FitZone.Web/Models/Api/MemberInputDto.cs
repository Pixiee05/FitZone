using System.ComponentModel.DataAnnotations;

namespace FitZone.Web.Models.Api;

// What the mobile app sends to create (POST) or update (PUT) a member.
// Same annotations as the Member model; only these fields can be set through the API.
public class MemberInputDto
{
    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, Phone]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(10)]
    public string? Gender { get; set; }

    public DateTime? DateOfBirth { get; set; }

    // Leave empty to use today's date.
    public DateTime? JoinDate { get; set; }

    [Required, StringLength(20)]
    public string MembershipStatus { get; set; } = "Active";

    public int? MembershipPlanId { get; set; }

    public void ApplyTo(Member member)
    {
        member.FullName = FullName;
        member.Email = Email;
        member.PhoneNumber = PhoneNumber;
        member.Gender = Gender;
        member.DateOfBirth = DateOfBirth?.Date;
        member.JoinDate = (JoinDate ?? DateTime.Today).Date;
        member.MembershipStatus = MembershipStatus;
        member.MembershipPlanId = MembershipPlanId;
    }
}
