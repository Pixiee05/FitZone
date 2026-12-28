using FitZone.Mobile.Models;
using FitZone.Mobile.Services;

namespace FitZone.Mobile.Views;

// Class bookings list: search, filter by status, tap a booking to edit, "+ Book" to add.
public partial class BookingsPage : ContentPage
{
    private static readonly string[] StatusFilters = { "All statuses", "Booked", "Attended", "Cancelled" };
    private readonly ApiService _api;
    private bool _ready;
    private bool _loading;

    public BookingsPage(ApiService api)
    {
        InitializeComponent();
        _api = api;
        StatusFilter.ItemsSource = StatusFilters;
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
            var status = StatusFilter.SelectedIndex > 0 ? StatusFilters[StatusFilter.SelectedIndex] : null;
            var bookings = await _api.GetBookingsAsync(Search.Text, status);
            BookingList.ItemsSource = bookings;
            CountLabel.Text = bookings.Count == 1 ? "1 booking" : $"{bookings.Count} bookings";
            CountLabel.IsVisible = true;
            ErrorLabel.IsVisible = false;
        }
        catch (ApiException ex)
        {
            ErrorLabel.Text = ex.Message;
            ErrorLabel.IsVisible = true;
            CountLabel.IsVisible = false;
        }
        finally
        {
            Refresh.IsRefreshing = false;
            _loading = false;
        }
    }

    private async void OnRefreshing(object? sender, EventArgs e) => await LoadAsync();

    private async void OnSearchPressed(object? sender, EventArgs e) => await LoadAsync();

    private async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrEmpty(e.NewTextValue)) await LoadAsync();
    }

    private async void OnFilterChanged(object? sender, EventArgs e)
    {
        if (_ready) await LoadAsync();
    }

    private async void OnAddClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(BookingFormPage));

    private async void OnBookingSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ClassBooking booking) return;
        BookingList.SelectedItem = null;
        await Shell.Current.GoToAsync(nameof(BookingFormPage), new Dictionary<string, object> { ["id"] = booking.ClassBookingId });
    }
}
