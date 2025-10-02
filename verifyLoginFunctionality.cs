using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace LoginTests
{
    [TestFixture]
    public class LoginTest
    {
        private IPlaywright _playwright;
        private IBrowser _browser;
        private IPage _page;

        // Constants for easier maintenance
        private const string LoginUrl = "https://practicetestautomation.com/practice-test-login/";
        private const string Username = "student";
        private const string Password = "Password123";
        private const string SuccessMessage = "Logged In Successfully";

        [SetUp]
        public async Task Setup()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
                SlowMo = 50 // slows down for visual debugging
            });

            var context = await _browser.NewContextAsync();
            _page = await context.NewPageAsync();
        }

        [Test]
        public async Task VerifyLoginFunctionality()
        {
            // Navigate to login page
            await _page.GotoAsync(LoginUrl);

            // Fill in credentials and submit
            await _page.FillAsync("#username", Username);
            await _page.FillAsync("#password", Password);
            await _page.ClickAsync("#submit");

            // Assert successful login
            var successLocator = _page.Locator(".post-title");
            await Expect(successLocator).ToHaveTextAsync(SuccessMessage, new LocatorAssertionsToHaveTextOptions
            {
                Timeout = 5000 // wait max 5 seconds
            });
        }

        [TearDown]
        public async Task TearDown()
        {
            if (_browser != null)
            {
                await _browser.CloseAsync();
            }
            _playwright?.Dispose();
        }
    }
}