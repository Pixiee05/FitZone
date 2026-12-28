using System.ComponentModel.DataAnnotations;

namespace FitZone.Web.Models;

public class Equipment
{
    public int EquipmentId { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Equipment Name")]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Category { get; set; } = string.Empty; // Cardio / Free Weights / Machines

    [Range(0, 500)]
    public int Quantity { get; set; }

    [Required, StringLength(20)]
    public string Condition { get; set; } = "Good"; // Good / Needs Repair / Out of Order

    [DataType(DataType.Date)]
    [Display(Name = "Last Maintenance")]
    public DateTime? LastMaintenanceDate { get; set; }
}