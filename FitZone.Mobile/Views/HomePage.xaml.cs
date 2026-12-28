using FitZone.Mobile.Services;

namespace FitZone.Mobile.Views;

public partial class HomePage : ContentPage
{
    private readonly ApiService _api;
    private bool _loading;

    public HomePage(ApiService api)
    {
        InitializeComponent();
        _api = api;
    }

    // Reload the numbers every time Home is shown
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadSummaryAsync();
    }

    private async void OnRefreshing(object? sender, EventArgs e) => await LoadSummaryAsync();

    private async Task LoadSummaryAsync()
    {
        if (_loading) return;
        _loading = true;
        DateLabel.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy");
        ServerLabel.Text = $"Server: {_api.ServerAddress}";
        Busy.IsVisible = Busy.IsRunning = true;
        try
        {
            var members = await _api.GetMembersAsync();
            var checkIns = await _api.GetAttendancesAsync();
            var classes = await _api.GetClassesAsync(upcomingOnly: true);
            var bookings = await _api.GetBookingsAsync(status: "Booked");

            InGymLabel.Text = checkIns.Count(a => a.IsInGym).ToString();
            MembersLabel.Text = $"{members.Count(m => m.MembershipStatus == "Active")} / {members.Count}";
            ClassesLabel.Text = classes.Count.ToString();
            BookingsLabel.Text = bookings.Count(b => b.ClassScheduleDateTime is null || b.ClassScheduleDateTime >= DateTime.Now).ToString();
            ErrorLabel.IsVisible = false;
        }
        catch (ApiException ex)
        {
            ErrorLabel.Text = ex.Message;
            ErrorLabel.IsVisible = true;
        }
        finally
        {
            Busy.IsVisible = Busy.IsRunning = false;
            Refresh.IsRefreshing = false;
            _loading = false;
        }
    }

    private async void OnNewCheckInClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(CheckInFormPage));

    private async void OnNewMemberClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(MemberFormPage));

    private async void OnNewBookingClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(BookingFormPage));
}
