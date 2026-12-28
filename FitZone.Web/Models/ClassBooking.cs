using System.ComponentModel.DataAnnotations;

namespace FitZone.Web.Models;

public class ClassBooking
{
    public int ClassBookingId { get; set; }

    [Display(Name = "Member")]
    public int MemberId { get; set; }
    public Member? Member { get; set; }

    [Display(Name = "Class")]
    public int TrainingClassId { get; set; }
    public TrainingClass? TrainingClass { get; set; }

    [DataType(DataType.DateTime)]
    [Display(Name = "Booking Date")]
    public DateTime BookingDate { get; set; } = DateTime.Now;

    [Required, StringLength(20)]
    public string Status { get; set; } = "Booked"; // Booked / Cancelled / Attended
}