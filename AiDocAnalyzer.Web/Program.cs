using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using AiDocAnalyzer.Web; // <-- match your project namespace
using System.Net.Http.Headers;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// HttpClient for API calls
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});

// Optional JWT provider
builder.Services.AddScoped<JwtTokenProvider>();

await builder.Build().RunAsync();

// Minimal JWT token provider
public class JwtTokenProvider
{
    private string? _token;

    public void SetToken(string token) => _token = token;

    public string? GetToken() => _token;

    public void ApplyToken(HttpClient client)
    {
        if (!string.IsNullOrWhiteSpace(_token))
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
    }
}
