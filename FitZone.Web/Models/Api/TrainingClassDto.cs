using System.Linq.Expressions;

namespace FitZone.Web.Models.Api;

// What the API sends back for one training class, including how many slots are left.
public class TrainingClassDto
{
    public int TrainingClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime ScheduleDateTime { get; set; }
    public int DurationMinutes { get; set; }
    public int Capacity { get; set; }
    public int BookedCount { get; set; }
    public int SlotsLeft => Math.Max(0, Capacity - BookedCount);
    public bool IsFull => BookedCount >= Capacity;
    public string? Location { get; set; }
    public int? TrainerId { get; set; }
    public string? TrainerName { get; set; }

    // Cancelled bookings do not take a slot.
    public static readonly Expression<Func<TrainingClass, TrainingClassDto>> Projection = c => new TrainingClassDto
    {
        TrainingClassId = c.TrainingClassId,
        ClassName = c.ClassName,
        Description = c.Description,
        ScheduleDateTime = c.ScheduleDateTime,
        DurationMinutes = c.DurationMinutes,
        Capacity = c.Capacity,
        BookedCount = c.ClassBookings!.Count(b => b.Status != "Cancelled"),
        Location = c.Location,
        TrainerId = c.TrainerId,
        TrainerName = c.Trainer != null ? c.Trainer.FullName : null
    };
}