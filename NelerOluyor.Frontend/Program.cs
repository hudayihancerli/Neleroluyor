using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Uygulamanın kök bileşenini (App.razor) belirtiyoruz.
builder.RootComponents.Add<NelerOluyor.Frontend.App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Eğer HTTP istekleri yapacaksak, temel adresi ayarlayan HttpClient ekliyoruz (Frontend dosyaları için)
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// CookieHandler kaydı
builder.Services.AddScoped<NelerOluyor.Frontend.Services.CookieHandler>();

// Backend API İstemcisi (ApiClient)
builder.Services.AddHttpClient<NelerOluyor.Frontend.Services.ApiClient>(client => 
{
    client.BaseAddress = new Uri("http://localhost:5117");
}).AddHttpMessageHandler<NelerOluyor.Frontend.Services.CookieHandler>();

builder.Services.AddScoped<NelerOluyor.Frontend.Services.LocalizationService>();

var host = builder.Build();

// Uygulama başlamadan önce kullanıcının seçtiği dili (p13n) yüklüyoruz
var loc = host.Services.GetRequiredService<NelerOluyor.Frontend.Services.LocalizationService>();
var js = host.Services.GetRequiredService<Microsoft.JSInterop.IJSRuntime>();
var savedLang = await js.InvokeAsync<string>("localStorage.getItem", "preferredLang");
await loc.ChangeLanguageAsync(string.IsNullOrEmpty(savedLang) ? "tr" : savedLang);

await host.RunAsync();
