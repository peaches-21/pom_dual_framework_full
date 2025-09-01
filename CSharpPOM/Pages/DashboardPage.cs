
using OpenQA.Selenium;
using SeleniumExtras.PageObjects;

namespace CSharpPOM.Pages
{
    public class DashboardPage : BasePage
    {
        public DashboardPage(IWebDriver driver) : base(driver) { }

        [FindsBy(How = How.CssSelector, Using = "div.example h2")]
        private IWebElement Heading { get; set; }

        public string GetHeading() => Heading.Text;
    }
}
