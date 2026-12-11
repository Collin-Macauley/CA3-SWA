using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace NeoTracker.E2ETests
{
    // Save Nasa API data as old tests kept getting random results.
    public abstract class E2ETestBase : PageTest
    {
        protected static string BaseUrl => Environment.GetEnvironmentVariable("E2E_BASE_URL") ?? "http://localhost:5209/";

        protected int NasaRequests { get; private set; }

        [SetUp]
        public async Task SetUpNasaMock()
        {
            SetDefaultExpectTimeout(15000);     // Blazor crash.
            NasaRequests = 0;
            await MockNasa(200, File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "TestData", "feed.json")));
        }

        // API call
        protected async Task MockNasa(int status, string body)
        {
            await Context.UnrouteAllAsync();
            await Context.RouteAsync("https://api.nasa.gov/**", async route =>
            {
                NasaRequests++;
                await route.FulfillAsync(new RouteFulfillOptions
                {
                    Status = status,
                    ContentType = "application/json",
                    Body = body,
                    Headers = new Dictionary<string, string> { ["Access-Control-Allow-Origin"] = "*" }
                });
            });
        }

        protected async Task OpenApp()
        {
            await Page.GotoAsync(BaseUrl);
        }

        protected ILocator Rows => Page.Locator("tbody tr");

        protected ILocator FirstName => Rows.First.Locator("td").First;
    }
}
