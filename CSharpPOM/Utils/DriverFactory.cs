
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using System;

namespace CSharpPOM.Utils
{
    public static class DriverFactory
    {
        [ThreadStatic]
        private static IWebDriver? driver;

        public static void Init(string browser = "chrome", bool headless = true)
        {
            if (driver != null) return;
            if (browser.Equals("firefox", StringComparison.OrdinalIgnoreCase))
            {
                new DriverManager().SetUpDriver(new FirefoxConfig());
                var opts = new FirefoxOptions();
                if (headless) opts.AddArgument("-headless");
                driver = new OpenQA.Selenium.Firefox.FirefoxDriver(opts);
            }
            else
            {
                new DriverManager().SetUpDriver(new ChromeConfig());
                var opts = new ChromeOptions();
                if (headless) opts.AddArgument("--headless=new");
                opts.AddArgument("--window-size=1920,1080");
                driver = new ChromeDriver(opts);
            }
        }

        public static IWebDriver GetDriver() => driver!;
        public static void QuitDriver() { driver?.Quit(); driver = null; }
    }
}
