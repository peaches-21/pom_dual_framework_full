
using OpenQA.Selenium;
using SeleniumExtras.PageObjects;

namespace CSharpPOM.Pages
{
    public abstract class BasePage
    {
        protected IWebDriver Driver;
        public BasePage(IWebDriver driver)
        {
            Driver = driver;
            PageFactory.InitElements(driver, this);
        }

        public string Title => Driver.Title;
    }
}
