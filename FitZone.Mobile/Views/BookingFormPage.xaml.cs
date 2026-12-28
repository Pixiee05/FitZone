using FitZone.Mobile.Models;
using FitZone.Mobile.Services;

namespace FitZone.Mobile.Views;

// New booking (no id, optional ?classId=3 to pre-select a class)
// or edit / cancel / delete an existing booking (?id=5).
public partial class BookingFormPage : ContentPage, IQueryAttributable
{
    private readonly ApiService _api;
    private int? _bookingId;
    private int? _preselectedClassId;
    private bool _loaded;
    private List<MemberOption> _members = new();
    private List<int> _classIds = new();
    private List<string> _statuses = new();

    public BookingFormPage(ApiService api)
    {
        InitializeComponent();
        _api = api;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _bookingId = FormHelpers.GetInt(query, "id");
        _preselectedClassId = FormHelpers.GetInt(query, "classId");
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
        var isEdit = _bookingId is not null;
        Title = isEdit ? "Edit Booking" : "Book a Class";
        StatusTitle.IsVisible = StatusPicker.IsVisible = isEdit;
        DeleteButton.IsVisible = isEdit;
        SetBusy(true);
        try
        {
            var options = await _api.GetBookingOptionsAsync();
            _members = options.Members;
            _statuses = options.Statuses;
            MemberPicker.ItemsSource = _members.Select(m => m.DisplayName).ToList();
            StatusPicker.ItemsSource = _statuses;

            // Upcoming classes from the server (ids and labels kept in the same order)
            _classIds = options.Classes.Select(c => c.TrainingClassId).ToList();
            var classLabels = options.Classes.Select(c => c.DisplayName).ToList();

            if (_bookingId is int id)
            {
                var booking = await _api.GetBookingAsync(id);

                // A booking for a past class: keep its class in the list so the form still shows it
                if (!_classIds.Contains(booking.TrainingClassId))
                {
                    _classIds.Insert(0, booking.TrainingClassId);
                    classLabels.Insert(0, $"{booking.ClassText} (already started)");
                }
                ClassPicker.ItemsSource = classLabels;

                MemberPicker.SelectedIndex = _members.FindIndex(m => m.MemberId == booking.MemberId);
                ClassPicker.SelectedIndex = _classIds.IndexOf(booking.TrainingClassId);
                StatusPicker.SelectedIndex = Math.Max(0, _statuses.IndexOf(booking.Status));
                CancelBookingButton.IsVisible = booking.Status == "Booked";
            }
            else
            {
                ClassPicker.ItemsSource = classLabels;
                if (_preselectedClassId is int classId)
                    ClassPicker.SelectedIndex = _classIds.IndexOf(classId);
                if (_classIds.Count == 0)
                    ShowError("There are no upcoming classes to book. Schedule one on the website first.");
            }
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

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;
        if (MemberPicker.SelectedIndex < 0 || MemberPicker.SelectedIndex >= _members.Count)
        {
            ShowError("Choose a member.");
            return;
        }
        if (ClassPicker.SelectedIndex < 0 || ClassPicker.SelectedIndex >= _classIds.Count)
        {
            ShowError("Choose a class.");
            return;
        }

        var input = new ClassBookingInput
        {
            MemberId = _members[MemberPicker.SelectedIndex].MemberId,
            TrainingClassId = _classIds[ClassPicker.SelectedIndex],
            Status = _bookingId is not null && StatusPicker.SelectedIndex >= 0 && StatusPicker.SelectedIndex < _statuses.Count
                ? _statuses[StatusPicker.SelectedIndex]
                : null
        };

        SetBusy(true);
        try
        {
            if (_bookingId is int id)
                await _api.UpdateBookingAsync(id, input);
            else
                await _api.CreateBookingAsync(input);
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

    private async void OnCancelBookingClicked(object? sender, EventArgs e)
    {
        if (_bookingId is not int id) return;
        var confirm = await DisplayAlert("Cancel booking?", "The member's slot will be freed for someone else.", "Cancel booking", "Keep");
        if (!confirm) return;

        SetBusy(true);
        try
        {
            await _api.CancelBookingAsync(id);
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
        if (_bookingId is not int id) return;
        var confirm = await DisplayAlert("Delete booking?", "This booking will be removed. This cannot be undone.", "Delete", "Cancel");
        if (!confirm) return;

        SetBusy(true);
        try
        {
            await _api.DeleteBookingAsync(id);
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
        CancelBookingButton.IsEnabled = !busy;
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }
}
