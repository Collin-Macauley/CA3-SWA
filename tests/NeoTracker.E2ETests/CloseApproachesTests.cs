using Microsoft.Playwright;

namespace NeoTracker.E2ETests
{
    public class CloseApproachesTests : E2ETestBase
    {
        [Test]
        public async Task ShowsStatsAndFirstPage()
        {
            await OpenApp();

            await Expect(Page.Locator(".card .fs-3").First).ToHaveTextAsync("11");
            await Expect(Rows).ToHaveCountAsync(10);
            await Expect(Page.GetByText("Page 1 of 2")).ToBeVisibleAsync();
        }

        [Test]
        public async Task NextPageShowsLastAsteroid()
        {
            await OpenApp();
            await Expect(Rows).ToHaveCountAsync(10);

            await Page.GetByRole(AriaRole.Button, new() { Name = "Next" }).ClickAsync();

            await Expect(Rows).ToHaveCountAsync(1);
            await Expect(Page.GetByText("Page 2 of 2")).ToBeVisibleAsync();
            await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Next" })).ToBeDisabledAsync();
        }

        [Test]
        public async Task HazardousFilterShowsOnlyHazardous()
        {
            await OpenApp();
            await Expect(Rows).ToHaveCountAsync(10);

            await Page.Locator("#hazardous").CheckAsync();

            await Expect(Rows).ToHaveCountAsync(3);
        }

        [Test]
        public async Task SortByNameAndReverse()
        {
            await OpenApp();
            var nameHeader = Page.GetByRole(AriaRole.Button, new() { Name = "Name" });

            await nameHeader.ClickAsync();
            await Expect(FirstName).ToHaveTextAsync("2026 T01");

            await nameHeader.ClickAsync();
            await Expect(FirstName).ToHaveTextAsync("2026 T11");
        }

        [Test]
        public async Task RangeOverSevenDaysShowsErrorWithoutCallingNasa()
        {
            await OpenApp();
            await Expect(Rows).ToHaveCountAsync(10);
            int requestsBefore = NasaRequests;

            await Page.Locator("#start").FillAsync("2026-12-01");
            await Page.Locator("#end").FillAsync("2026-12-20");
            await Page.GetByRole(AriaRole.Button, new() { Name = "Search" }).ClickAsync();

            await Expect(Page.Locator(".validation-message")).ToContainTextAsync("can't be more than 7 days");
            Assert.That(NasaRequests, Is.EqualTo(requestsBefore));
        }

        [Test]
        public async Task EndBeforeStartShowsError()
        {
            await OpenApp();

            await Page.Locator("#start").FillAsync("2026-12-10");
            await Page.Locator("#end").FillAsync("2026-12-01");
            await Page.GetByRole(AriaRole.Button, new() { Name = "Search" }).ClickAsync();

            await Expect(Page.Locator(".validation-message")).ToContainTextAsync("on or after the start date");
        }

        [Test]
        public async Task NasaRateLimitShowsFriendlyError()
        {
            await MockNasa(429, "{}");

            await OpenApp();

            await Expect(Page.Locator(".alert-danger")).ToContainTextAsync("Too many requests");
        }

        [Test]
        public async Task SizeComparisonStartsWithLargestAsteroid()
        {
            await OpenApp();

            await Expect(Page.Locator(".card-title")).ToHaveTextAsync("Size it up: 2026 T04");
        }

        [Test]
        public async Task ClickingARowUpdatesSizeComparison()
        {
            await OpenApp();
            await Page.GetByRole(AriaRole.Button, new() { Name = "Name" }).ClickAsync();

            await Rows.First.ClickAsync();

            await Expect(Page.Locator(".card-title")).ToHaveTextAsync("Size it up: 2026 T01");
            await Expect(Rows.First).ToHaveClassAsync(new System.Text.RegularExpressions.Regex("table-active"));
        }
    }
}
