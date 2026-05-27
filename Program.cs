using Blazored.LocalStorage;
using CyberCafe.Client.Auth;
using CyberCafe.Client.Http;
using CyberCafe.Client.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<CyberCafe.Client.App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// ── Cấu hình ────────────────────────────────────────────────────────────────
var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
                 ?? "http://localhost:5000/";

// ── LocalStorage (Blazored) ──────────────────────────────────────────────────
builder.Services.AddBlazoredLocalStorage();

// ── Authorization Core ────────────────────────────────────────────────────────
builder.Services.AddAuthorizationCore();

// ── UserStateService (Singleton — chia sẻ state toàn app) ────────────────────
builder.Services.AddSingleton<UserStateService>();

// ── Custom AuthenticationStateProvider ───────────────────────────────────────
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<CustomAuthStateProvider>());

// ── HTTP Handler (inject Bearer token tự động) ────────────────────────────────
builder.Services.AddTransient<AuthorizationMessageHandler>();

// ── Named HttpClient "BackendApi" với AuthorizationMessageHandler ─────────────
builder.Services.AddHttpClient("BackendApi",
        client => client.BaseAddress = new Uri(apiBaseUrl))
    .AddHttpMessageHandler<AuthorizationMessageHandler>();

// ── HttpClient mặc định (scoped) — dùng trong tất cả các service ─────────────
builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("BackendApi"));

// ── Application Services ──────────────────────────────────────────────────────
builder.Services.AddScoped<IAccountService, AccountService>();   // AccountService phải đăng ký trước AuthService
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IBookingService, BookingService>();

await builder.Build().RunAsync();
