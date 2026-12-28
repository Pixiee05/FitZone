using FitZone.Mobile.Models;
using FitZone.Mobile.Services;

namespace FitZone.Mobile.Views;

// Read-only class schedule with slots left. "Book" opens the booking form for that class.
public partial class ClassesPage : ContentPage
{
    private readonly ApiService _api;
    private bool _loading;

    public ClassesPage(ApiService api)
    {
        InitializeComponent();
        _api = api;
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
            var classes = await _api.GetClassesAsync(upcomingOnly: !PastSwitch.IsToggled, search: Search.Text);
            ClassList.ItemsSource = classes;
            CountLabel.Text = classes.Count == 1 ? "1 class" : $"{classes.Count} classes";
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

    private async void OnPastToggled(object? sender, ToggledEventArgs e) => await LoadAsync();

    private async void OnBookClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { BindingContext: TrainingClass trainingClass }) return;
        await Shell.Current.GoToAsync(nameof(BookingFormPage), new Dictionary<string, object> { ["classId"] = trainingClass.TrainingClassId });
    }
}
