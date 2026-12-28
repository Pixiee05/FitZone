using FitZone.Mobile.Models;
using FitZone.Mobile.Services;

namespace FitZone.Mobile.Views;

// Check-in log: filter, quick "Check out", tap a record to edit, "+ Check in" to add.
public partial class CheckInPage : ContentPage
{
    private static readonly string[] Filters = { "All check-ins", "In gym now", "Checked out", "Today" };
    private readonly ApiService _api;
    private List<Attendance> _all = new();
    private bool _ready;
    private bool _loading;

    public CheckInPage(ApiService api)
    {
        InitializeComponent();
        _api = api;
        StatusFilter.ItemsSource = Filters;
        StatusFilter.SelectedIndex = 0;
        _ready = true;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        if (_loading) return;
        _loading = true;
        try
        {
            _all = await _api.GetAttendancesAsync();
            ErrorLabel.IsVisible = false;
            ApplyFilter();
        }
        catch (ApiException ex)
        {
            ErrorLabel.Text = ex.Message;
            ErrorLabel.IsVisible = true;
            SummaryLabel.IsVisible = false;
        }
        finally
        {
            Refresh.IsRefreshing = false;
            _loading = false;
        }
    }

    // The Check-in API returns every record, so search and filters run on the phone
    private void ApplyFilter()
    {
        IEnumerable<Attendance> items = _all;
        var search = Search.Text?.Trim();
        if (!string.IsNullOrEmpty(search))
            items = items.Where(a => a.MemberText.Contains(search, StringComparison.OrdinalIgnoreCase));

        items = StatusFilter.SelectedIndex switch
        {
            1 => items.Where(a => a.IsInGym),
            2 => items.Where(a => !a.IsInGym),
            3 => items.Where(a => a.CheckInTime.Date == DateTime.Today),
            _ => items
        };

        CheckInList.ItemsSource = items.ToList();
        var inGym = _all.Count(a => a.IsInGym);
        var today = _all.Count(a => a.CheckInTime.Date == DateTime.Today);
        SummaryLabel.Text = $"{inGym} in gym now · {today} check-ins today";
        SummaryLabel.IsVisible = true;
    }

    private async void OnRefreshing(object? sender, EventArgs e) => await LoadAsync();

    private void OnSearchPressed(object? sender, EventArgs e) => ApplyFilter();

    private void OnSearchTextChanged(object? sender, TextChangedEventArgs e) => ApplyFilter();

    private void OnFilterChanged(object? sender, EventArgs e)
    {
        if (_ready) ApplyFilter();
    }

    private async void OnAddClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(CheckInFormPage));

    private async void OnCheckInSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Attendance attendance) return;
        CheckInList.SelectedItem = null;
        await Shell.Current.GoToAsync(nameof(CheckInFormPage), new Dictionary<string, object> { ["id"] = attendance.AttendanceId });
    }

    private async void OnCheckOutClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { BindingContext: Attendance attendance }) return;
        try
        {
            await _api.CheckOutAsync(attendance.AttendanceId);
            await LoadAsync();
        }
        catch (ApiException ex)
        {
            await DisplayAlert("Check-out failed", ex.Message, "OK");
        }
    }
}
