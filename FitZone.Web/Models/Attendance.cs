using System.ComponentModel.DataAnnotations;

namespace FitZone.Web.Models;

public class Attendance
{
    public int AttendanceId { get; set; }

    [Display(Name = "Member")]
    public int MemberId { get; set; }
    public Member? Member { get; set; }

    [DataType(DataType.DateTime)]
    [Display(Name = "Check-in Time")]
    public DateTime CheckInTime { get; set; } = DateTime.Now;

    [DataType(DataType.DateTime)]
    [Display(Name = "Check-out Time")]
    public DateTime? CheckOutTime { get; set; }
}