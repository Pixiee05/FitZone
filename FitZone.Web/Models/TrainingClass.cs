using System.ComponentModel.DataAnnotations;

namespace FitZone.Web.Models;

public class TrainingClass
{
    public int TrainingClassId { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Class Name")]
    public string ClassName { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }

    [DataType(DataType.DateTime)]
    [Display(Name = "Schedule")]
    public DateTime ScheduleDateTime { get; set; }

    [Range(15, 240)]
    [Display(Name = "Duration (Minutes)")]
    public int DurationMinutes { get; set; } = 60;

    [Range(1, 100)]
    public int Capacity { get; set; } = 20;

    [StringLength(100)]
    public string? Location { get; set; }

    // Foreign key: a class may have no trainer (e.g. if the trainer is deleted)
    [Display(Name = "Trainer")]
    public int? TrainerId { get; set; }
    public Trainer? Trainer { get; set; }

    public ICollection<ClassBooking>? ClassBookings { get; set; }
}