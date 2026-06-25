using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using VolunteerPortal.Client;
using VolunteerPortal.Client.Services;
using VolunteerPortal.Client.Services.DataService;
using VolunteerPortal.Client.Services.UserService;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddMudServices();

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<iDataService, DataService>();
builder.Services.AddScoped<iUserService, UserService>();
builder.Services.AddScoped<iAuthService, AuthService>();

await builder.Build().RunAsync();
