using System.Linq.Expressions;

namespace FitZone.Web.Models.Api;

// What the API sends back for one class booking. Flat on purpose (no navigation
// properties), so the JSON has no loops and the mobile app gets names directly.
public class ClassBookingDto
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

    // Used inside EF queries (.Select(ClassBookingDto.Projection)) so only the needed columns are read.
    public static readonly Expression<Func<ClassBooking, ClassBookingDto>> Projection = b => new ClassBookingDto
    {
        ClassBookingId = b.ClassBookingId,
        MemberId = b.MemberId,
        MemberName = b.Member != null ? b.Member.FullName : null,
        TrainingClassId = b.TrainingClassId,
        ClassName = b.TrainingClass != null ? b.TrainingClass.ClassName : null,
        ClassScheduleDateTime = b.TrainingClass != null ? b.TrainingClass.ScheduleDateTime : (DateTime?)null,
        TrainerName = b.TrainingClass != null && b.TrainingClass.Trainer != null ? b.TrainingClass.Trainer.FullName : null,
        Location = b.TrainingClass != null ? b.TrainingClass.Location : null,
        BookingDate = b.BookingDate,
        Status = b.Status
    };
}