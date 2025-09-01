
package com.example.tests;

import com.example.pages.LoginPage;
import com.example.pages.DashboardPage;
import org.testng.Assert;
import org.testng.annotations.DataProvider;
import org.testng.annotations.Test;

public class LoginTest extends BaseTest {

    @Test
    public void validLoginShowsSuccess() {
        LoginPage login = new LoginPage(DriverFactory.getDriver()).open()
            .withUsername("tomsmith").withPassword("SuperSecretPassword!");
        login.submit();
        DashboardPage dash = new DashboardPage(DriverFactory.getDriver());
        Assert.assertTrue(dash.getHeading().contains("Secure Area"));
    }

    @DataProvider(name = "invalidCreds")
    public Object[][] invalidCreds() {
        return new Object[][] {
            {"wrong","wrong"},
            {"",""},
            {"tomsmith","wrongpass"}
        };
    }

    @Test(dataProvider = "invalidCreds")
    public void invalidLoginShowsError(String user, String pass) {
        LoginPage login = new LoginPage(DriverFactory.getDriver()).open()
            .withUsername(user).withPassword(pass);
        login.submit();
        Assert.assertTrue(login.getFlashMessage().toLowerCase().contains("invalid"), "Expected invalid message");
    }
}
