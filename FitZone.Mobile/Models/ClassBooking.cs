namespace FitZone.Mobile.Models;

// One class booking, as sent by GET api/classbookings (matches ClassBookingDto).
public class ClassBooking
{
    public int ClassBookingId { get; set; }
    public int MemberId { get; set; }
    public string? MemberName { get; set; }
    public int TrainingClassId { get; set; }
    public string? ClassName { get; set; }
    public DateTime? ClassScheduleDateTime { get; set; }
    public string? TrainerName { get; set; }
    public string? Location { get; set; }
    public DateTime BookingDate { get; set; }
    public string Status { get; set; } = string.Empty;

    // Display helpers for the screens
    public string MemberText => MemberName ?? "Unknown member";
    public string ClassText => ClassScheduleDateTime is DateTime when
        ? $"{ClassName} · {when:ddd dd MMM, h:mm tt}"
        : ClassName ?? "Class";
    public string DetailText => $"{TrainerName ?? "Trainer unassigned"} · Booked {BookingDate:dd MMM yyyy}";
    public Color StatusColor => Status switch
    {
        "Booked" => Color.FromArgb("#1B3550"),
        "Attended" => Color.FromArgb("#17392F"),
        _ => Color.FromArgb("#28374B")
    };
    public Color StatusTextColor => Status switch
    {
        "Booked" => Color.FromArgb("#9DCAFF"),
        "Attended" => Color.FromArgb("#BCEAC4"),
        _ => Color.FromArgb("#B2C2D8")
    };
}

// What the app sends to create or update a booking (matches ClassBookingInputDto).
public class ClassBookingInput
{
    public int MemberId { get; set; }
    public int TrainingClassId { get; set; }
    public string? Status { get; set; }
}

// A member in the booking form dropdown.
public class MemberOption
{
    public int MemberId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string MembershipStatus { get; set; } = string.Empty;

    public string DisplayName => MembershipStatus == "Active" ? FullName : $"{FullName} ({MembershipStatus})";
}

// Dropdown values for the booking form, from GET api/classbookings/options.
public class BookingOptions
{
    public List<string> Statuses { get; set; } = new();
    public List<MemberOption> Members { get; set; } = new();
    public List<TrainingClass> Classes { get; set; } = new();
}
