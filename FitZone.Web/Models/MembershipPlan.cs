using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitZone.Web.Models;

public class MembershipPlan
{
    public int MembershipPlanId { get; set; }

    [Required, StringLength(50)]
    [Display(Name = "Plan Name")]
    public string PlanName { get; set; } = string.Empty;

    [Range(1, 24)]
    [Display(Name = "Duration (Months)")]
    public int DurationMonths { get; set; }

    [Range(0, 10000)]
    [Column(TypeName = "decimal(10,2)")]
    [Display(Name = "Price (RM)")]
    public decimal Price { get; set; }

    [StringLength(250)]
    public string? Description { get; set; }

    public ICollection<Member>? Members { get; set; }
}