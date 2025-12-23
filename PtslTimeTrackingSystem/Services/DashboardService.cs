using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using PtslTimeTrackingSystem.Client.Models;
using PtslTimeTrackingSystem.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net;

namespace PtslTimeTrackingSystem.Services
{
    public class DashboardService
    {
        private readonly HttpClient _http;
        private readonly ILocalStorageService _localStorage;
        private readonly NavigationManager _navigation;
        public DashboardService(HttpClient http,
                                ILocalStorageService localStorage,
                                NavigationManager navigation)
        {
            _http = http;
            _localStorage = localStorage;
            _navigation = navigation;
        }
        public async Task<DashboardStatus> GetDashboardDataTodayAsync()
        {
            try
            {
                var token = await _localStorage.GetItemAsync<string>("authToken");
                if (string.IsNullOrEmpty(token))
                {
                    _navigation.NavigateTo("/login");
                    return new DashboardStatus();
                }
                var request = new HttpRequestMessage(HttpMethod.Get, "api/Status/GetTodayStatus");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var response = await _http.SendAsync(request);
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    await _localStorage.RemoveItemAsync("authToken");
                    _navigation.NavigateTo("/login");
                    return new DashboardStatus();
                }
                response.EnsureSuccessStatusCode();
                var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<DashboardStatus>>();
                return apiResponse?.Data ?? new DashboardStatus();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching dashboard data: {ex.Message}");
                return new DashboardStatus();
            }
        }

        public async Task<DashboardStatus> GetDashboardDataAsync()
        {
            try
            {
                var token = await _localStorage.GetItemAsync<string>("authToken");
                if (string.IsNullOrEmpty(token))
                {
                    _navigation.NavigateTo("/login");
                    return new DashboardStatus();
                }
                var request = new HttpRequestMessage(HttpMethod.Get, "api/Status/GetWeeklyAttendanceGraph");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var response = await _http.SendAsync(request);
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    await _localStorage.RemoveItemAsync("authToken");
                    _navigation.NavigateTo("/login");
                    return new DashboardStatus();
                }
                response.EnsureSuccessStatusCode();
                var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<DashboardStatus>>();
                return apiResponse?.Data ?? new DashboardStatus();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching dashboard data: {ex.Message}");
                return new DashboardStatus();
            }
        }
    }
}
