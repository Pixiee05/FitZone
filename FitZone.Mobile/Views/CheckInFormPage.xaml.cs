using FitZone.Mobile.Models;
using FitZone.Mobile.Services;

namespace FitZone.Mobile.Views;

// New check-in (no id) or edit / check out / delete an existing record (?id=5).
public partial class CheckInFormPage : ContentPage, IQueryAttributable
{
    private readonly ApiService _api;
    private int? _attendanceId;
    private bool _loaded;
    private List<Member> _members = new();

    public CheckInFormPage(ApiService api)
    {
        InitializeComponent();
        _api = api;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _attendanceId = FormHelpers.GetInt(query, "id");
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
        Title = _attendanceId is null ? "New Check-in" : "Edit Check-in";
        DeleteButton.IsVisible = _attendanceId is not null;
        CheckInDatePicker.MaximumDate = DateTime.Today;
        CheckOutDatePicker.MaximumDate = DateTime.Today;
        SetBusy(true);
        try
        {
            _members = await _api.GetMembersAsync();
            MemberPicker.ItemsSource = _members.Select(m => m.DisplayName).ToList();

            if (_attendanceId is int id)
            {
                var attendance = await _api.GetAttendanceAsync(id);
                MemberPicker.SelectedIndex = _members.FindIndex(m => m.MemberId == attendance.MemberId);
                CheckInDatePicker.Date = attendance.CheckInTime.Date;
                CheckInTimePicker.Time = attendance.CheckInTime.TimeOfDay;
                CheckedOutCheck.IsChecked = attendance.CheckOutTime.HasValue;
                var outTime = attendance.CheckOutTime ?? DateTime.Now;
                CheckOutDatePicker.Date = outTime.Date;
                CheckOutTimePicker.Time = outTime.TimeOfDay;
                CheckOutNowButton.IsVisible = attendance.IsInGym;
            }
            else
            {
                var now = DateTime.Now;
                CheckInDatePicker.Date = now.Date;
                CheckInTimePicker.Time = now.TimeOfDay;
                CheckedOutCheck.IsChecked = false;
                CheckOutDatePicker.Date = now.Date;
                CheckOutTimePicker.Time = now.TimeOfDay;
            }
            CheckOutGrid.IsVisible = CheckedOutCheck.IsChecked;
            SetBusy(false);
        }
        catch (ApiException ex)
        {
            ShowError(ex.Message);
            Busy.IsVisible = Busy.IsRunning = false;
            SaveButton.IsEnabled = false;
            DeleteButton.IsEnabled = false;
        }
    }

    private void OnCheckedOutChanged(object? sender, CheckedChangedEventArgs e) => CheckOutGrid.IsVisible = e.Value;

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;
        if (MemberPicker.SelectedIndex < 0 || MemberPicker.SelectedIndex >= _members.Count)
        {
            ShowError("Choose a member.");
            return;
        }

        var checkIn = FormHelpers.ReadDate(CheckInDatePicker.Date) + FormHelpers.ReadTime(CheckInTimePicker.Time);
        DateTime? checkOut = CheckedOutCheck.IsChecked
            ? FormHelpers.ReadDate(CheckOutDatePicker.Date) + FormHelpers.ReadTime(CheckOutTimePicker.Time)
            : null;

        if (checkIn > DateTime.Now.AddMinutes(5))
        {
            ShowError("Check-in time cannot be in the future.");
            return;
        }
        if (checkOut is DateTime outTime && outTime < checkIn)
        {
            ShowError("Check-out time must be after check-in time.");
            return;
        }

        var input = new AttendanceInput
        {
            MemberId = _members[MemberPicker.SelectedIndex].MemberId,
            CheckInTime = checkIn,
            CheckOutTime = checkOut
        };

        SetBusy(true);
        try
        {
            if (_attendanceId is int id)
                await _api.UpdateAttendanceAsync(id, input);
            else
                await _api.CreateAttendanceAsync(input);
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

    private async void OnCheckOutNowClicked(object? sender, EventArgs e)
    {
        if (_attendanceId is not int id) return;
        SetBusy(true);
        try
        {
            await _api.CheckOutAsync(id);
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
        if (_attendanceId is not int id) return;
        var confirm = await DisplayAlert("Delete check-in?", "This check-in record will be removed. This cannot be undone.", "Delete", "Cancel");
        if (!confirm) return;

        SetBusy(true);
        try
        {
            await _api.DeleteAttendanceAsync(id);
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
        CheckOutNowButton.IsEnabled = !busy;
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }
}
