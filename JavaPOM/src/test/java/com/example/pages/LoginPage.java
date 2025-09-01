
package com.example.pages;

import com.example.base.BasePage;
import org.openqa.selenium.WebDriver;
import org.openqa.selenium.WebElement;
import org.openqa.selenium.support.FindBy;

public class LoginPage extends BasePage {

    public LoginPage(WebDriver driver) { super(driver); }

    @FindBy(id = "username") private WebElement username;
    @FindBy(id = "password") private WebElement password;
    @FindBy(css = "button[type='submit']") private WebElement loginButton;
    @FindBy(id = "flash") private WebElement flash;

    public LoginPage open() {
        driver.get(com.example.utils.ConfigReader.get("base.url") + "/login");
        return this;
    }

    public LoginPage withUsername(String u) { username.clear(); username.sendKeys(u); return this; }
    public LoginPage withPassword(String p) { password.clear(); password.sendKeys(p); return this; }

    public void submit() { loginButton.click(); }

    public String getFlashMessage() { return flash.getText(); }
}
