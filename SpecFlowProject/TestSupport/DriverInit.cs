using Microsoft.Playwright;

namespace SpecFlowProject.TestSupport
{
    public class DriverInit
    {
        private const float DefaultTimeoutInSeconds = 30f;

        public Task<IBrowser> GetChromeDriverAsync(
            string[]? args = null,
            float? timeout = DefaultTimeoutInSeconds,
            bool? headless = true,
            float? slowMo = null,
            string? traceDir = null)
        {
            var options = CreateOptions(args, timeout, headless, slowMo, traceDir);
            options.Channel = "chrome";
            return LaunchBrowserAsync(BrowserType.Chromium, options);
        }

        public Task<IBrowser> GetFirefoxDriverAsync(
            string[]? args = null,
            float? timeout = DefaultTimeoutInSeconds,
            bool? headless = true,
            float? slowMo = null,
            string? traceDir = null)
        {
            var options = CreateOptions(args, timeout, headless, slowMo, traceDir);
            return LaunchBrowserAsync(BrowserType.Firefox, options);
        }

        public Task<IBrowser> GetEdgeDriverAsync(
            string[]? args = null,
            float? timeout = DefaultTimeoutInSeconds,
            bool? headless = true,
            float? slowMo = null,
            string? traceDir = null)
        {
            var options = CreateOptions(args, timeout, headless, slowMo, traceDir);
            options.Channel = "msedge";
            return LaunchBrowserAsync(BrowserType.Chromium, options);
        }

        public Task<IBrowser> GetChromiumDriverAsync(
            string[]? args = null,
            float? timeout = DefaultTimeoutInSeconds,
            bool? headless = true,
            float? slowMo = null,
            string? traceDir = null)
        {
            var options = CreateOptions(args, timeout, headless, slowMo, traceDir);
            return LaunchBrowserAsync(BrowserType.Chromium, options);
        }

        public Task<IBrowser> GetWebKitDriverAsync(
            string[]? args = null,
            float? timeout = DefaultTimeoutInSeconds,
            bool? headless = true,
            float? slowMo = null,
            string? traceDir = null)
        {
            var options = CreateOptions(args, timeout, headless, slowMo, traceDir);
            return LaunchBrowserAsync(BrowserType.Webkit, options);
        }

        private static BrowserTypeLaunchOptions CreateOptions(
            string[]? args,
            float? timeoutSeconds,
            bool? headless,
            float? slowMo,
            string? traceDir)
        {
            return new BrowserTypeLaunchOptions
            {
                Args = args,
                Timeout = timeoutSeconds.HasValue ? timeoutSeconds.Value * 1000 : null,
                Headless = headless,
                SlowMo = slowMo,
                TracesDir = traceDir
            };
        }

        private static async Task<IBrowser> LaunchBrowserAsync(string browserType, BrowserTypeLaunchOptions options)
        {
            var playwright = await Playwright.CreateAsync();
            return await playwright[browserType].LaunchAsync(options);
        }
    }
}