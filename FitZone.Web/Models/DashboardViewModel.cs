namespace FitZone.Web.Models;

// Data for the FitZone home dashboard (Views/Home/Index.cshtml).
public class DashboardViewModel
{
    public int TotalMembers { get; set; }
    public int ActiveMembers { get; set; }
    public int InGymNow { get; set; }
    public int CheckInsToday { get; set; }
    public int MembershipPlanCount { get; set; }
    public int TrainerCount { get; set; }
    public int UpcomingClassCount { get; set; }
    public int ActiveBookingCount { get; set; }

    public List<TrainingClass> UpcomingClasses { get; set; } = new();
    public List<Attendance> RecentCheckIns { get; set; } = new();

    // Number of check-ins in each hour of the day (index 0 = midnight) over the last 30 days.
    public int[] CheckInsByHour { get; set; } = new int[24];
}