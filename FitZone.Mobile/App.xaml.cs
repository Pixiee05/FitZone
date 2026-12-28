using Microsoft.Extensions.DependencyInjection;

namespace FitZone.Mobile
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Always use the dark theme so the app matches the FitZone website
            UserAppTheme = AppTheme.Dark;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}
