namespace FitZone.Mobile.Models;

// One check-in record, as sent by GET api/attendances (matches AttendanceDto).
public class Attendance
{
    public int AttendanceId { get; set; }
    public int MemberId { get; set; }
    public string? MemberName { get; set; }
    public DateTime CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }

    // Display helpers for the screens
    public bool IsInGym => CheckOutTime is null;
    public string MemberText => MemberName ?? "Unknown member";
    public string StatusText => IsInGym ? "In gym" : "Checked out";
    public Color StatusColor => IsInGym ? Color.FromArgb("#17392F") : Color.FromArgb("#28374B");
    public Color StatusTextColor => IsInGym ? Color.FromArgb("#BCEAC4") : Color.FromArgb("#B2C2D8");
    public string CheckInText => $"In: {CheckInTime:ddd dd MMM, h:mm tt}";
    public string CheckOutText => CheckOutTime is DateTime outTime ? $"Out: {outTime:h:mm tt} · {DurationText}" : $"Still in the gym · {DurationText}";
    public string DurationText
    {
        get
        {
            var span = (CheckOutTime ?? DateTime.Now) - CheckInTime;
            if (span < TimeSpan.Zero) span = TimeSpan.Zero;
            return span.TotalHours >= 1 ? $"{(int)span.TotalHours}h {span.Minutes}m" : $"{span.Minutes}m";
        }
    }
}

// What the app sends to create or update a check-in (matches AttendanceInput).
public class AttendanceInput
{
    public int MemberId { get; set; }
    public DateTime CheckInTime { get; set; }
    public DateTime? CheckOutTime { get; set; }
}
