using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using PtslTimeTrackingSystem;
using PtslTimeTrackingSystem.Client.Services;
using PtslTimeTrackingSystem.Services;
using Blazored.LocalStorage;
using System.Net.Http.Headers;
using PtslTimeTrackingSystem.Models;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configure HttpClient with AuthHandler
builder.Services.AddScoped<AuthHeaderHandler>();

builder.Services.AddHttpClient("AuthAPI", client =>
{
    //client.BaseAddress = new Uri("https://localhost:7114/");
    client.BaseAddress = new Uri("http://103.95.97.156:2024/");
    client.DefaultRequestHeaders.Accept.Add(
        new MediaTypeWithQualityHeaderValue("application/json"));
})
.AddHttpMessageHandler<AuthHeaderHandler>();

// Make HttpClient available for injection without named client
builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("AuthAPI"));

// Authentication and Authorization
//builder.Services.AddAuthorizationCore();

//builder.Services.AddScoped<CustomAuthStateProvider>();
//builder.Services.AddScoped<AuthenticationStateProvider>(provider => provider.GetRequiredService<CustomAuthStateProvider>());
//builder.Services.AddScoped<AuthService>();

builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(provider =>
    provider.GetRequiredService<CustomAuthStateProvider>());

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AttendanceService>();

builder.Services.AddScoped(async provider =>
{
    var localStorage = provider.GetRequiredService<ILocalStorageService>();
    var token = await localStorage.GetItemAsync<string>("authToken");

    var httpClient = new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };

    if (!string.IsNullOrWhiteSpace(token))
    {
        httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }

    builder.Services.AddHttpClient("AuthAPI", client =>
    {
        client.BaseAddress = new Uri("https://localhost:7114");
        client.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    }).AddHttpMessageHandler<AuthHeaderHandler>();

    builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>()
        .CreateClient("AuthAPI"));


    return httpClient;
});

// Other services
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddMudServices();

await builder.Build().RunAsync();
