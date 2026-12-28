using System.ComponentModel.DataAnnotations;

namespace FitZone.Web.Models;

public class Trainer
{
    public int TrainerId { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, Phone]
    [Display(Name = "Phone Number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Specialization { get; set; } = string.Empty; // e.g. Strength & Conditioning, Futsal Conditioning

    public ICollection<TrainingClass>? TrainingClasses { get; set; }
}