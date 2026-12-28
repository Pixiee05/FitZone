namespace FitZone.Mobile.Models;

// One membership plan (from the Plans list in GET api/members/options).
public class MembershipPlan
{
    public int MembershipPlanId { get; set; }
    public string PlanName { get; set; } = string.Empty;
    public int DurationMonths { get; set; }
    public decimal Price { get; set; }

    public string PriceText => $"RM {Price:0.00}";
    public string DurationText => DurationMonths == 1 ? "1 month" : $"{DurationMonths} months";
    public string DisplayName => $"{PlanName} ({PriceText} / {DurationText})";
}
