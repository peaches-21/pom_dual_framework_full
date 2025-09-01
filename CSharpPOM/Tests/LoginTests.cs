
using NUnit.Framework;
using CSharpPOM.Pages;

namespace CSharpPOM.Tests
{
    public class LoginTests : BaseTest
    {
        [Test]
        public void ValidLogin_ShowsDashboard()
        {
            var login = new LoginPage(Utils.DriverFactory.GetDriver()).Open()
                .EnterUsername("tomsmith").EnterPassword("SuperSecretPassword!");
            login.Submit();
            var dash = new DashboardPage(Utils.DriverFactory.GetDriver());
            Assert.IsTrue(dash.GetHeading().Contains("Secure Area"));
        }

        [Test]
        public void InvalidLogin_ShowsError()
        {
            var login = new LoginPage(Utils.DriverFactory.GetDriver()).Open()
                .EnterUsername("wrong").EnterPassword("wrong");
            login.Submit();
            Assert.IsTrue(login.GetFlash().ToLower().Contains("invalid"));
        }
    }
}
