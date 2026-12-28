using FitZone.Mobile.Views;

namespace FitZone.Mobile
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Form pages opened from the lists (they are not in the ☰ menu)
            Routing.RegisterRoute(nameof(MemberFormPage), typeof(MemberFormPage));
            Routing.RegisterRoute(nameof(CheckInFormPage), typeof(CheckInFormPage));
            Routing.RegisterRoute(nameof(BookingFormPage), typeof(BookingFormPage));
        }
    }
}
