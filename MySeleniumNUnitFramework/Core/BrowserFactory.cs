using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Remote;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;

namespace MySeleniumNUnitFramework.Core;

public class BrowserFactory
{
    public static IWebDriver GetDriver(string browserType, bool headless = false, bool remote = false)
    {
        IWebDriver driver = browserType.ToLower() switch
        {
            "chrome" => CreateChromeDriver(headless, remote),
            "firefox" => CreateFirefoxDriver(headless, remote),
            "edge" => CreateEdgeDriver(headless, remote),
            _ => CreateChromeDriver(headless, remote) // Default to Chrome
        };

        driver.Manage().Window.Maximize();
        driver.Navigate().GoToUrl($"{Configuration.BaseUrl}");
        driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);
        
        // Accept Cookie to close popup, it is up to webside
        try
        {
            var cookieButton = driver.FindElement(By.XPath("//button[@class='js-cookie-consent-agree cookie-consent__agree btn  btn-outline-warning']"));
            if (cookieButton.Displayed)
            {
                cookieButton.Click();
            }
        }
        catch (NoSuchElementException)
        {
            // Button doesn't present, do nothing
        }
        
        return driver;
    }

    // Initialization of Chrome Driver
    private static IWebDriver CreateChromeDriver(bool headless, bool remote)
    {
        new DriverManager().SetUpDriver(new ChromeConfig());
        var options = new ChromeOptions();
        if (headless) options.AddArgument("--headless");
        options.AddArgument("--disable-gpu");
        options.AddArgument("--no-sandbox");
        if (remote)
        {
            try
            {
                var hubUrl = new Uri(Configuration.HubUrl);
                return new RemoteWebDriver(hubUrl, options.ToCapabilities(), TimeSpan.FromSeconds(30));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Failed to connect to RemoteWebDriver at {Configuration.HubUrl}");
                Console.WriteLine($"[DETAILS] {ex.Message}");
                throw;
            }
        }
        return new ChromeDriver(options);
    }

    // Initialization of Firefox Driver
    private static IWebDriver CreateFirefoxDriver(bool headless, bool remote)
    {
        new DriverManager().SetUpDriver(new FirefoxConfig());
        var options = new FirefoxOptions();
        if (headless) options.AddArgument("--headless");
        if (remote)
        {
            try
            {
                var hubUrl = new Uri(Configuration.HubUrl);
                return new RemoteWebDriver(hubUrl, options.ToCapabilities(), TimeSpan.FromSeconds(30));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Failed to connect to RemoteWebDriver at {Configuration.HubUrl}");
                Console.WriteLine($"[DETAILS] {ex.Message}");
                throw;
            }
        }
        return new FirefoxDriver(options);
    }

    // Initialization of Edge Driver
    private static IWebDriver CreateEdgeDriver(bool headless, bool remote)
    {
        new DriverManager().SetUpDriver(new EdgeConfig());
        var options = new EdgeOptions();
        if (headless) options.AddArgument("--headless");
        if (remote)
        {
            try
            {
                var hubUrl = new Uri(Configuration.HubUrl);
                return new RemoteWebDriver(hubUrl, options.ToCapabilities(), TimeSpan.FromSeconds(30));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Failed to connect to RemoteWebDriver at {Configuration.HubUrl}");
                Console.WriteLine($"[DETAILS] {ex.Message}");
                throw;
            }
        }
        return new EdgeDriver(options);
    }
}