
using TechTalk.SpecFlow;
using CSharpPOM.Utils;

[Binding]
public class Hooks
{
    [BeforeScenario]
    public void BeforeScenario()
    {
        var json = System.Text.Json.JsonDocument.Parse(System.IO.File.ReadAllText("appsettings.json")).RootElement;
        var browser = json.GetProperty("Browser").GetString()!;
        var headless = json.GetProperty("Headless").GetBoolean();
        DriverFactory.Init(browser, headless);
    }

    [AfterScenario]
    public void AfterScenario()
    {
        DriverFactory.QuitDriver();
    }
}
