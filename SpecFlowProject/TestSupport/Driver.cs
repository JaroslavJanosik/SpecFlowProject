using Microsoft.Playwright;

namespace SpecFlowProject.TestSupport;

public class Driver : IAsyncDisposable
{
    private readonly DriverInit _driverInit;
    private readonly Task<IBrowser> _browserInstance;
    public Task<IPage> Page { get; private set; }
    public Task<ITracing> Tracing { get; private set; }

    public Driver(DriverInit driverInit)
    {
        _driverInit = driverInit;
        var playwrightConfig = PlaywrightConfig.Load("pw.settings.json");
        _browserInstance = BrowserInit(playwrightConfig);
        var browserContext = CreateBrowserContextAsync(_browserInstance);
        Tracing = CreateTracingAsync(browserContext);
        Page = CreatePageAsync(browserContext);
    }

    public async ValueTask DisposeAsync()
    {
        var browser = await _browserInstance;
        await browser.CloseAsync();
    }

    private async Task<IBrowser> BrowserInit(PlaywrightConfig config)
    {
        return config.Browser switch
        {
            Browser.Chrome => await _driverInit.GetChromeDriverAsync(config.Arguments, config.DefaultTimeout,
                config.Headless, config.SlowMo, config.TraceDir),
            Browser.Firefox => await _driverInit.GetFirefoxDriverAsync(config.Arguments, config.DefaultTimeout,
                config.Headless, config.SlowMo, config.TraceDir),
            Browser.Edge => await _driverInit.GetEdgeDriverAsync(config.Arguments, config.DefaultTimeout,
                config.Headless, config.SlowMo, config.TraceDir),
            Browser.Chromium => await _driverInit.GetChromiumDriverAsync(config.Arguments, config.DefaultTimeout,
                config.Headless, config.SlowMo, config.TraceDir),
            Browser.Webkit => await _driverInit.GetWebKitDriverAsync(config.Arguments, config.DefaultTimeout,
                config.Headless, config.SlowMo, config.TraceDir),
            _ => throw new NotImplementedException($"Support for browser {config.Browser} is not implemented yet"),
        };
    }

    private static async Task<IBrowserContext> CreateBrowserContextAsync(Task<IBrowser> browser)
    {
        var actualBrowser = await browser;
        return await actualBrowser.NewContextAsync();
    }

    private static async Task<ITracing> CreateTracingAsync(Task<IBrowserContext> browserContext)
    {
        return await browserContext.ContinueWith(t => t.Result.Tracing);
    }

    private static async Task<IPage> CreatePageAsync(Task<IBrowserContext> browserContext)
    {
        var context = await browserContext;
        return await context.NewPageAsync();
    }
}