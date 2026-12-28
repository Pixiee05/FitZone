namespace FitZone.Mobile.Models;

// One training class, as sent by GET api/trainingclasses (matches TrainingClassDto).
public class TrainingClass
{
    public int TrainingClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime ScheduleDateTime { get; set; }
    public int DurationMinutes { get; set; }
    public int Capacity { get; set; }
    public int BookedCount { get; set; }
    public int SlotsLeft { get; set; }
    public bool IsFull { get; set; }
    public string? Location { get; set; }
    public int? TrainerId { get; set; }
    public string? TrainerName { get; set; }

    // Display helpers for the screens
    public string ScheduleText => $"{ScheduleDateTime:ddd dd MMM, h:mm tt} · {DurationMinutes} min";
    public string TrainerLocationText => $"{TrainerName ?? "Trainer unassigned"} · {Location ?? "Location not set"}";
    public string SlotsText => IsFull ? "FULL" : $"{SlotsLeft} of {Capacity} slots left";
    public Color SlotsColor => IsFull ? Color.FromArgb("#FFA4B7") : SlotsLeft <= 3 ? Color.FromArgb("#FBD891") : Color.FromArgb("#BCEAC4");
    public bool CanBook => !IsFull && ScheduleDateTime > DateTime.Now;
    public string DisplayName => $"{ClassName} · {ScheduleDateTime:dd MMM, h:mm tt} ({SlotsText})";
}
