using Blazored.LocalStorage;
using PtslTimeTrackingSystem.Client.Services; // Make sure this is the right namespace
using PtslTimeTrackingSystem.Client.Models;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace PtslTimeTrackingSystem.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ILocalStorageService _localStorage;
        private readonly CustomAuthStateProvider _authStateProvider;

        public AuthService(HttpClient httpClient, ILocalStorageService localStorage, CustomAuthStateProvider authStateProvider)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
            _authStateProvider = authStateProvider;
        }

        public async Task<ApiResponse<AuthResponse>> Login(LoginModel loginModel)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/AdminAuthentication/Login", loginModel);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponse>>();

                if (result?.Data?.Token != null)
                {
                    // ✅ Save token to local storage
                    await _localStorage.SetItemAsync("authToken", result.Data.Token);

                    // ✅ Notify the auth provider
                    _authStateProvider.NotifyUserAuthentication(result.Data.Token);

                    // ✅ Attach token to all requests
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", result.Data.Token);
                }

                return result!;
            }
            catch (HttpRequestException httpEx)
            {
                return new ApiResponse<AuthResponse>
                {
                    StatusCode = (int)(httpEx.StatusCode ?? HttpStatusCode.BadRequest),
                    Message = $"Network error: {httpEx.Message}",
                    Data = null
                };
            }
            catch (JsonException jsonEx)
            {
                return new ApiResponse<AuthResponse>
                {
                    StatusCode = 500,
                    Message = $"Failed to parse response: {jsonEx.Message}",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<AuthResponse>
                {
                    StatusCode = 500,
                    Message = $"Unexpected error: {ex.Message}",
                    Data = null
                };
            }
        }

        public async Task Logout()
        {
            await _localStorage.RemoveItemAsync("authToken");
            _authStateProvider.NotifyUserLogout();
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }
    }
}
