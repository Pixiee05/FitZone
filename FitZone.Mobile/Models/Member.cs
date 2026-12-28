namespace FitZone.Mobile.Models;

// One member, as sent by GET api/members (matches MemberDto on the web side).
public class Member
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

    // Display helpers for the screens
    public string ContactText => $"{Email} · {PhoneNumber}";
    public string PlanText => MembershipPlanName ?? "No plan";
    public string DisplayName => MembershipStatus == "Active" ? FullName : $"{FullName} ({MembershipStatus})";
    // Badge colours match the website (site.css status badges)
    public Color StatusColor => MembershipStatus switch
    {
        "Active" => Color.FromArgb("#17392F"),
        "Suspended" => Color.FromArgb("#491F32"),
        _ => Color.FromArgb("#28374B")
    };
    public Color StatusTextColor => MembershipStatus switch
    {
        "Active" => Color.FromArgb("#BCEAC4"),
        "Suspended" => Color.FromArgb("#FFA4B7"),
        _ => Color.FromArgb("#B2C2D8")
    };
}

// What the app sends to create or update a member (matches MemberInputDto).
public class MemberInput
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Gender { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public DateTime? JoinDate { get; set; }
    public string MembershipStatus { get; set; } = "Active";
    public int? MembershipPlanId { get; set; }
}

// Dropdown values for the member form, from GET api/members/options.
public class MemberOptions
{
    public List<string> Genders { get; set; } = new();
    public List<string> Statuses { get; set; } = new();
    public List<MembershipPlan> Plans { get; set; } = new();
}
