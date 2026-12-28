namespace FitZone.Mobile.Services;

// Where the mobile app finds the FitZone.Web API.
// The port must match the "http" address in FitZone.Web/Properties/launchSettings.json.
public static class ApiConfig
{
    public const int Port = 5201;

#if ANDROID
    // The Android emulator reaches the laptop's localhost through 10.0.2.2
    public static readonly string BaseUrl = $"http://10.0.2.2:{Port}/";
#else
    // Windows (and other desktop targets) can use localhost directly
    public static readonly string BaseUrl = $"http://localhost:{Port}/";
#endif
}