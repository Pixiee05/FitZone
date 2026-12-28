namespace FitZone.Mobile.Services;

// Thrown by ApiService with a message that can be shown to the user as-is.
public class ApiException : Exception
{
    public ApiException(string message) : base(message) { }
}
