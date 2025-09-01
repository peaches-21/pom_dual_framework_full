
package com.example.pages;

import com.example.base.BasePage;
import org.openqa.selenium.WebDriver;
import org.openqa.selenium.support.FindBy;
import org.openqa.selenium.WebElement;

public class DashboardPage extends BasePage {

    public DashboardPage(WebDriver driver) { super(driver); }

    @FindBy(css = "div.example h2") private WebElement heading;

    public String getHeading() {
        return heading.getText();
    }
}
