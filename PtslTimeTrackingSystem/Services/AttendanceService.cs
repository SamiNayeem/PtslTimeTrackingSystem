using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using PtslTimeTrackingSystem.Models;
using PtslTimeTrackingSystem.Client.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net;
using PtslTimeTrackingSystem.Models.PtslTimeTrackingSystem.Models;

namespace PtslTimeTrackingSystem.Services
{
    public class AttendanceService
    {
        private readonly HttpClient _http;
        private readonly ILocalStorageService _localStorage;
        private readonly NavigationManager _navigation;

        public AttendanceService(
            HttpClient http,
            ILocalStorageService localStorage,
            NavigationManager navigation)
        {
            _http = http;
            _localStorage = localStorage;
            _navigation = navigation;
        }

        public async Task<AttendanceResponse> GetAttendanceAsync(string? ptslId, int month, int year)
        {
            try
            {
                var token = await _localStorage.GetItemAsync<string>("authToken");
                if (string.IsNullOrEmpty(token))
                {
                    _navigation.NavigateTo("/login");
                    return new AttendanceResponse();
                }

                var request = new HttpRequestMessage(HttpMethod.Post, "api/AdminViewAttendance/ViewAttendance")
                {
                    Content = JsonContent.Create(new AttendanceFilter
                    {
                        PtslId = ptslId,
                        Month = month,
                        Year = year
                    })
                };

                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var response = await _http.SendAsync(request);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    await _localStorage.RemoveItemAsync("authToken");
                    _navigation.NavigateTo("/login");
                    return new AttendanceResponse();
                }

                if (!response.IsSuccessStatusCode)
                {
                    var msg = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"API Error: {msg}");
                    return new AttendanceResponse();
                }

                var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse<AttendanceResponse>>();
                return apiResponse?.Data ?? new AttendanceResponse();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching attendance: {ex.Message}");
                return new AttendanceResponse();
            }
        }

    }

    public class ApiResponse<T>
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }
}