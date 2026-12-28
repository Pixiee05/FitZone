using FitZone.Mobile.Models;
using FitZone.Mobile.Services;

namespace FitZone.Mobile.Views;

// Add a new member (no id) or edit / delete an existing one (?id=5).
public partial class MemberFormPage : ContentPage, IQueryAttributable
{
    private readonly ApiService _api;
    private int? _memberId;
    private bool _loaded;
    private List<string> _genders = new();
    private List<string> _statuses = new();
    private List<MembershipPlan> _plans = new();

    public MemberFormPage(ApiService api)
    {
        InitializeComponent();
        _api = api;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _memberId = FormHelpers.GetInt(query, "id");
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_loaded) return;
        _loaded = true;
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        Title = _memberId is null ? "New Member" : "Edit Member";
        DeleteButton.IsVisible = _memberId is not null;
        SetBusy(true);
        try
        {
            var options = await _api.GetMemberOptionsAsync();
            _genders = options.Genders;
            _statuses = options.Statuses;
            _plans = options.Plans;

            GenderPicker.ItemsSource = new List<string> { "Not specified" }.Concat(_genders).ToList();
            StatusPicker.ItemsSource = _statuses;
            PlanPicker.ItemsSource = new List<string> { "No plan" }.Concat(_plans.Select(p => p.DisplayName)).ToList();
            DobPicker.MaximumDate = DateTime.Today.AddDays(-1);
            JoinDatePicker.MaximumDate = DateTime.Today;

            if (_memberId is int id)
            {
                var member = await _api.GetMemberAsync(id);
                NameEntry.Text = member.FullName;
                EmailEntry.Text = member.Email;
                PhoneEntry.Text = member.PhoneNumber;
                GenderPicker.SelectedIndex = member.Gender is null ? 0 : _genders.IndexOf(member.Gender) + 1;
                HasDobCheck.IsChecked = member.DateOfBirth.HasValue;
                DobPicker.Date = member.DateOfBirth ?? DateTime.Today.AddYears(-20);
                JoinDatePicker.Date = member.JoinDate;
                StatusPicker.SelectedIndex = Math.Max(0, _statuses.IndexOf(member.MembershipStatus));
                PlanPicker.SelectedIndex = member.MembershipPlanId is int planId
                    ? _plans.FindIndex(p => p.MembershipPlanId == planId) + 1
                    : 0;
                StatsLabel.Text = $"Check-ins: {member.AttendanceCount} · Class bookings: {member.ClassBookingCount}";
                StatsLabel.IsVisible = true;
            }
            else
            {
                GenderPicker.SelectedIndex = 0;
                HasDobCheck.IsChecked = false;
                DobPicker.Date = DateTime.Today.AddYears(-20);
                JoinDatePicker.Date = DateTime.Today;
                StatusPicker.SelectedIndex = Math.Max(0, _statuses.IndexOf("Active"));
                PlanPicker.SelectedIndex = 0;
            }
            DobPicker.IsEnabled = HasDobCheck.IsChecked;
        }
        catch (ApiException ex)
        {
            ShowError(ex.Message);
            SaveButton.IsEnabled = false;
            DeleteButton.IsEnabled = false;
            return;
        }
        finally
        {
            Busy.IsVisible = Busy.IsRunning = false;
        }
        SetBusy(false);
    }

    private void OnHasDobChanged(object? sender, CheckedChangedEventArgs e) => DobPicker.IsEnabled = e.Value;

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;
        var name = (NameEntry.Text ?? string.Empty).Trim();
        var email = (EmailEntry.Text ?? string.Empty).Trim();
        var phone = (PhoneEntry.Text ?? string.Empty).Trim();
        if (name.Length == 0 || email.Length == 0 || phone.Length == 0)
        {
            ShowError("Full name, email and phone number are required.");
            return;
        }

        var input = new MemberInput
        {
            FullName = name,
            Email = email,
            PhoneNumber = phone,
            Gender = GenderPicker.SelectedIndex > 0 ? _genders[GenderPicker.SelectedIndex - 1] : null,
            DateOfBirth = HasDobCheck.IsChecked ? FormHelpers.ReadDate(DobPicker.Date) : (DateTime?)null,
            JoinDate = FormHelpers.ReadDate(JoinDatePicker.Date),
            MembershipStatus = StatusPicker.SelectedIndex >= 0 && StatusPicker.SelectedIndex < _statuses.Count
                ? _statuses[StatusPicker.SelectedIndex]
                : "Active",
            MembershipPlanId = PlanPicker.SelectedIndex > 0 ? _plans[PlanPicker.SelectedIndex - 1].MembershipPlanId : (int?)null
        };

        SetBusy(true);
        try
        {
            if (_memberId is int id)
                await _api.UpdateMemberAsync(id, input);
            else
                await _api.CreateMemberAsync(input);
            await Shell.Current.GoToAsync("..");
        }
        catch (ApiException ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (_memberId is not int id) return;
        var confirm = await DisplayAlert("Delete member?",
            "This also deletes this member's check-ins and class bookings. This cannot be undone.",
            "Delete", "Cancel");
        if (!confirm) return;

        SetBusy(true);
        try
        {
            await _api.DeleteMemberAsync(id);
            await Shell.Current.GoToAsync("..");
        }
        catch (ApiException ex)
        {
            ShowError(ex.Message);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        Busy.IsVisible = Busy.IsRunning = busy;
        SaveButton.IsEnabled = !busy;
        DeleteButton.IsEnabled = !busy;
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }
}
