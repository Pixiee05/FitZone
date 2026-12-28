namespace FitZone.Mobile.Services;

// Small helpers shared by the form pages.
public static class FormHelpers
{
    // Reads a navigation parameter such as ?id=5 (it can arrive as an int or as text).
    public static int? GetInt(IDictionary<string, object> query, string key)
    {
        if (!query.TryGetValue(key, out var value) || value is null) return null;
        if (value is int number) return number;
        if (value is string text && int.TryParse(text, out var parsed)) return parsed;
        return null;
    }

    // Reads the value of a DatePicker (works whether Date is DateTime or DateTime?).
    public static DateTime ReadDate(object? value) => value is DateTime date ? date.Date : DateTime.Today;

    // Reads the value of a TimePicker (works whether Time is TimeSpan or TimeSpan?).
    public static TimeSpan ReadTime(object? value) => value is TimeSpan time ? time : TimeSpan.Zero;
}
