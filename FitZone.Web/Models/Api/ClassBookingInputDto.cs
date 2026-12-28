using System.ComponentModel.DataAnnotations;

namespace FitZone.Web.Models.Api;

// What the mobile app sends to create (POST) or update (PUT) a class booking.
// On create the status is always "Booked"; on update it can be Booked, Attended or Cancelled.
public class ClassBookingInputDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Choose a member.")]
    public int MemberId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a class.")]
    public int TrainingClassId { get; set; }

    // Ignored on create. Leave empty on update to keep the current status.
    [StringLength(20)]
    public string? Status { get; set; }
}