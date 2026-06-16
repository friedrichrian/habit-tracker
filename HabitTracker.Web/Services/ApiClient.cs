// file: /home/fikriansyah/Projects/playground/experiments/HabitTracker/HabitTracker.Web/Services/ApiClient.cs

using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using HabitTracker.Shared.DTOs.Auth;
using HabitTracker.Shared.DTOs.Habits;
using HabitTracker.Shared.DTOs.Analytics;
using HabitTracker.Web.Auth;
using System.Collections.Generic;

namespace HabitTracker.Web.Services;

public class ApiClient
{
    private readonly HttpClient _http;
    private readonly CustomAuthStateProvider _authStateProvider;

    public ApiClient(HttpClient http, CustomAuthStateProvider authStateProvider)
    {
        _http = http;
        _authStateProvider = authStateProvider;
    }

    private async Task PrepareHeaderAsync()
    {
        var token = await _authStateProvider.GetTokenAsync();
        if (!string.IsNullOrEmpty(token))
        {
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    // Auth
    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", request);
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }
        return null;
    }

    public async Task<bool> RegisterAsync(RegisterRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", request);
        return response.IsSuccessStatusCode;
    }

    // Habits
    public async Task<List<HabitDto>?> GetHabitsAsync()
    {
        await PrepareHeaderAsync();
        return await _http.GetFromJsonAsync<List<HabitDto>>("api/habits");
    }

    // Analytics
    public async Task<AnalyticsSummaryDto?> GetAnalyticsSummaryAsync()
    {
        await PrepareHeaderAsync();
        return await _http.GetFromJsonAsync<AnalyticsSummaryDto>("api/analytics/summary");
    }
}
