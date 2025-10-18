using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using IdentityAdminPortal;
using MudBlazor.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Configuration;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Explicitly add appsettings.json as a configuration source
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

// Get BaseAddress from configuration
var baseAddress = builder.Configuration["ApiSettings:BaseAddress"];

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(baseAddress!) }); // Use baseAddress

// Add authorization services
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<LocalStorageService>();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<RoleService>();
builder.Services.AddMudServices();

await builder.Build().RunAsync();
