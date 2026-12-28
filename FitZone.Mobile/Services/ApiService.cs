using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FitZone.Mobile.Models;

namespace FitZone.Mobile.Services;

// Every call the mobile app makes to the FitZone.Web API lives here.
// Pages call these methods and show ApiException.Message when something goes wrong.
public class ApiService
{
    private const string NoConnectionMessage =
        "Cannot reach the FitZone server. Make sure FitZone.Web is running, then try again.";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _http;

    public ApiService(HttpClient http) => _http = http;

    public string ServerAddress => _http.BaseAddress?.ToString() ?? string.Empty;

    // ---------------- Members (api/members) ----------------

    public Task<List<Member>> GetMembersAsync(string? search = null, string? status = null) =>
        GetAsync<List<Member>>("api/members" + Query(("search", search), ("status", status)));

    public Task<Member> GetMemberAsync(int id) => GetAsync<Member>($"api/members/{id}");

    public Task<MemberOptions> GetMemberOptionsAsync() => GetAsync<MemberOptions>("api/members/options");

    public Task CreateMemberAsync(MemberInput input) => SendAsync(HttpMethod.Post, "api/members", input);

    public Task UpdateMemberAsync(int id, MemberInput input) => SendAsync(HttpMethod.Put, $"api/members/{id}", input);

    public Task DeleteMemberAsync(int id) => SendAsync(HttpMethod.Delete, $"api/members/{id}");

    // ---------------- Membership plans (read-only) ----------------

    public async Task<List<MembershipPlan>> GetPlansAsync() => (await GetMemberOptionsAsync()).Plans;

    // ---------------- Check-in (api/attendances) ----------------

    public Task<List<Attendance>> GetAttendancesAsync() => GetAsync<List<Attendance>>("api/attendances");

    public Task<Attendance> GetAttendanceAsync(int id) => GetAsync<Attendance>($"api/attendances/{id}");

    public Task CreateAttendanceAsync(AttendanceInput input) => SendAsync(HttpMethod.Post, "api/attendances", input);

    public Task UpdateAttendanceAsync(int id, AttendanceInput input) => SendAsync(HttpMethod.Put, $"api/attendances/{id}", input);

    public Task CheckOutAsync(int id) => SendAsync(HttpMethod.Post, $"api/attendances/{id}/checkout");

    public Task DeleteAttendanceAsync(int id) => SendAsync(HttpMethod.Delete, $"api/attendances/{id}");

    // ---------------- Class schedule (api/trainingclasses, read-only) ----------------

    public Task<List<TrainingClass>> GetClassesAsync(bool upcomingOnly = true, string? search = null) =>
        GetAsync<List<TrainingClass>>("api/trainingclasses" + Query(("upcomingOnly", upcomingOnly ? "true" : "false"), ("search", search)));

    public Task<TrainingClass> GetClassAsync(int id) => GetAsync<TrainingClass>($"api/trainingclasses/{id}");

    // ---------------- Class bookings (api/classbookings) ----------------

    public Task<List<ClassBooking>> GetBookingsAsync(string? search = null, string? status = null, int? memberId = null) =>
        GetAsync<List<ClassBooking>>("api/classbookings" + Query(("search", search), ("status", status), ("memberId", memberId?.ToString())));

    public Task<ClassBooking> GetBookingAsync(int id) => GetAsync<ClassBooking>($"api/classbookings/{id}");

    public Task<BookingOptions> GetBookingOptionsAsync() => GetAsync<BookingOptions>("api/classbookings/options");

    public Task CreateBookingAsync(ClassBookingInput input) => SendAsync(HttpMethod.Post, "api/classbookings", input);

    public Task UpdateBookingAsync(int id, ClassBookingInput input) => SendAsync(HttpMethod.Put, $"api/classbookings/{id}", input);

    public Task CancelBookingAsync(int id) => SendAsync(HttpMethod.Post, $"api/classbookings/{id}/cancel");

    public Task DeleteBookingAsync(int id) => SendAsync(HttpMethod.Delete, $"api/classbookings/{id}");

    // ---------------- Helpers ----------------

    private async Task<T> GetAsync<T>(string url)
    {
        var response = await SendRequestAsync(() => _http.GetAsync(url));
        await EnsureSuccessAsync(response);
        var result = await response.Content.ReadFromJsonAsync<T>(JsonOptions);
        return result ?? throw new ApiException("The server sent an empty response.");
    }

    private async Task SendAsync(HttpMethod method, string url, object? body = null)
    {
        var request = new HttpRequestMessage(method, url);
        if (body is not null)
            request.Content = JsonContent.Create(body, body.GetType(), options: JsonOptions);
        var response = await SendRequestAsync(() => _http.SendAsync(request));
        await EnsureSuccessAsync(response);
    }

    private static async Task<HttpResponseMessage> SendRequestAsync(Func<Task<HttpResponseMessage>> send)
    {
        try
        {
            return await send();
        }
        catch (HttpRequestException)
        {
            throw new ApiException(NoConnectionMessage);
        }
        catch (TaskCanceledException)
        {
            throw new ApiException("The server took too long to answer. Please try again.");
        }
    }

    // Turns an error response into a readable message:
    // field errors (ValidationProblem), Problem("...") details, or a plain text message.
    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        if (response.StatusCode == HttpStatusCode.NotFound)
            throw new ApiException("This record was not found. It may have been deleted on the website.");

        var body = await response.Content.ReadAsStringAsync();
        throw new ApiException(ReadErrorMessage(body) ?? $"Something went wrong (error {(int)response.StatusCode}).");
    }

    private static string? ReadErrorMessage(string body)
    {
        if (string.IsNullOrWhiteSpace(body)) return null;
        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;

            if (root.ValueKind == JsonValueKind.String)
                return root.GetString();

            if (root.ValueKind == JsonValueKind.Object)
            {
                if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                {
                    var messages = new List<string>();
                    foreach (var field in errors.EnumerateObject())
                    {
                        if (field.Value.ValueKind != JsonValueKind.Array) continue;
                        foreach (var message in field.Value.EnumerateArray())
                        {
                            var text = message.GetString();
                            if (!string.IsNullOrWhiteSpace(text) && !messages.Contains(text))
                                messages.Add(text);
                        }
                    }
                    if (messages.Count > 0) return string.Join("\n", messages);
                }
                if (root.TryGetProperty("detail", out var detail) && detail.ValueKind == JsonValueKind.String)
                    return detail.GetString();
                if (root.TryGetProperty("title", out var title) && title.ValueKind == JsonValueKind.String)
                    return title.GetString();
            }
        }
        catch (JsonException)
        {
            // Not JSON (for example a plain text message from the Check-in API)
            return body.Length > 300 ? body[..300] : body;
        }
        return null;
    }

    private static string Query(params (string Name, string? Value)[] parts)
    {
        var pairs = parts
            .Where(p => !string.IsNullOrWhiteSpace(p.Value))
            .Select(p => $"{p.Name}={Uri.EscapeDataString(p.Value!.Trim())}")
            .ToList();
        return pairs.Count == 0 ? string.Empty : "?" + string.Join("&", pairs);
    }
}
