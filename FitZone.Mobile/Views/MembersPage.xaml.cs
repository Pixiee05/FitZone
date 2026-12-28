using FitZone.Mobile.Models;
using FitZone.Mobile.Services;

namespace FitZone.Mobile.Views;

// Members list: search, filter by status, tap a member to edit, "+ Add" to register.
public partial class MembersPage : ContentPage
{
    private static readonly string[] StatusFilters = { "All statuses", "Active", "Inactive", "Suspended" };
    private readonly ApiService _api;
    private bool _ready;
    private bool _loading;

    public MembersPage(ApiService api)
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
            var members = await _api.GetMembersAsync(Search.Text, status);
            MemberList.ItemsSource = members;
            CountLabel.Text = members.Count == 1 ? "1 member" : $"{members.Count} members";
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
        // Reload the full list when the search box is cleared
        if (string.IsNullOrEmpty(e.NewTextValue)) await LoadAsync();
    }

    private async void OnFilterChanged(object? sender, EventArgs e)
    {
        if (_ready) await LoadAsync();
    }

    private async void OnAddClicked(object? sender, EventArgs e) =>
        await Shell.Current.GoToAsync(nameof(MemberFormPage));

    private async void OnMemberSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Member member) return;
        MemberList.SelectedItem = null;
        await Shell.Current.GoToAsync(nameof(MemberFormPage), new Dictionary<string, object> { ["id"] = member.MemberId });
    }
}
