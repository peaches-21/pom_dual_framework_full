
using OpenQA.Selenium;
using SeleniumExtras.PageObjects;

namespace CSharpPOM.Pages
{
    public class LoginPage : BasePage
    {
        public LoginPage(IWebDriver driver) : base(driver) { }

        [FindsBy(How = How.Id, Using = "username")]
        private IWebElement Username { get; set; }

        [FindsBy(How = How.Id, Using = "password")]
        private IWebElement Password { get; set; }

        [FindsBy(How = How.CssSelector, Using = "button[type='submit']")]
        private IWebElement LoginButton { get; set; }

        [FindsBy(How = How.Id, Using = "flash")]
        private IWebElement Flash { get; set; }

        public LoginPage Open()
        {
            var baseUrl = System.Text.Json.JsonDocument.Parse(System.IO.File.ReadAllText("appsettings.json")).RootElement.GetProperty("BaseUrl").GetString();
            Driver.Navigate().GoToUrl(baseUrl + "/login");
            return this;
        }

        public LoginPage EnterUsername(string user) { Username.Clear(); Username.SendKeys(user); return this; }
        public LoginPage EnterPassword(string pass) { Password.Clear(); Password.SendKeys(pass); return this; }

        public void Submit() => LoginButton.Click();
        public string GetFlash() => Flash.Text;
    }
}
