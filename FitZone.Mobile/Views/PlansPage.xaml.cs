using FitZone.Mobile.Services;

namespace FitZone.Mobile.Views;

// Read-only list of membership plans (data comes from api/members/options).
public partial class PlansPage : ContentPage
{
    private readonly ApiService _api;
    private bool _loading;

    public PlansPage(ApiService api)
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
            var plans = await _api.GetPlansAsync();
            PlanList.ItemsSource = plans.OrderBy(p => p.Price).ToList();
            ErrorLabel.IsVisible = false;
        }
        catch (ApiException ex)
        {
            ErrorLabel.Text = ex.Message;
            ErrorLabel.IsVisible = true;
        }
        finally
        {
            Refresh.IsRefreshing = false;
            _loading = false;
        }
    }

    private async void OnRefreshing(object? sender, EventArgs e) => await LoadAsync();
}
