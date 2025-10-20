using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using IdentityAdminPortal;
using MudBlazor.Services;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Explicitly add appsettings.json as a configuration source
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

// Get BaseAddress from configuration
var baseAddress = builder.Configuration["ApiSettings:BaseAddress"];

// Register the custom handler
builder.Services.AddTransient<UnauthorizedHandler>();

// Register and configure the default HttpClient to be used in the application
builder.Services.AddHttpClient(Microsoft.Extensions.Options.Options.DefaultName, client =>
{
    client.BaseAddress = new Uri(baseAddress!);
}).AddHttpMessageHandler<UnauthorizedHandler>();


// Add authorization services
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<LocalStorageService>();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<RoleService>();
builder.Services.AddMudServices();

await builder.Build().RunAsync();
