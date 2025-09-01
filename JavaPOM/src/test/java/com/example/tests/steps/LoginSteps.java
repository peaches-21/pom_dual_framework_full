
package com.example.tests.steps;

import com.example.pages.LoginPage;
import io.cucumber.java.en.*;
import static org.testng.Assert.*;

public class LoginSteps {
    private LoginPage login;

    @Given("I open the login page")
    public void openLogin() {
        login = new LoginPage(com.example.utils.DriverFactory.getDriver()).open();
    }

    @When("I enter valid credentials")
    public void enterCreds() {
        login.withUsername("tomsmith").withPassword("SuperSecretPassword!").submit();
    }

    @Then("I should see dashboard")
    public void shouldSeeDashboard() {
        assertTrue(new com.example.pages.DashboardPage(com.example.utils.DriverFactory.getDriver()).getHeading().contains("Secure Area"));
    }
}
