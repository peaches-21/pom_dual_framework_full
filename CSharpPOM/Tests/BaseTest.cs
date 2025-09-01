
using NUnit.Framework;
using CSharpPOM.Utils;
using System;

namespace CSharpPOM.Tests
{
    public class BaseTest
    {
        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            var json = System.Text.Json.JsonDocument.Parse(System.IO.File.ReadAllText("appsettings.json")).RootElement;
            var browser = json.GetProperty("Browser").GetString()!;
            var headless = json.GetProperty("Headless").GetBoolean();
            DriverFactory.Init(browser, headless);
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            DriverFactory.QuitDriver();
        }
    }
}
