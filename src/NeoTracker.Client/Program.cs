using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using NeoTracker.Client.Services;

namespace NeoTracker.Client
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            // NASA settings come from wwwroot/appsettings.json (and appsettings.Development.json locally)
            string baseUrl = builder.Configuration["Nasa:BaseUrl"] ?? "https://api.nasa.gov/";
            string apiKey = builder.Configuration["Nasa:ApiKey"] ?? "pcGG87qzm6cc8bbbWThWcm8hJBggbgBkpGpD6zgz";
            builder.Services.AddScoped(sp => new NasaService(new HttpClient { BaseAddress = new Uri(baseUrl) }, apiKey));

            await builder.Build().RunAsync();
        }
    }
}
