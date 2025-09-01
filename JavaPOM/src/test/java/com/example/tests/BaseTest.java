
package com.example.tests;

import com.example.utils.DriverFactory;
import com.example.utils.ConfigReader;
import io.qameta.allure.Attachment;
import org.openqa.selenium.OutputType;
import org.openqa.selenium.TakesScreenshot;
import org.openqa.selenium.WebDriver;
import org.testng.annotations.*;

public class BaseTest {
    @BeforeClass
    public void beforeClass() {
        String browser = System.getProperty("browser", ConfigReader.get("browser"));
        boolean headless = Boolean.parseBoolean(System.getProperty("headless", ConfigReader.get("headless")));
        DriverFactory.initDriver(browser, headless);
    }

    @AfterClass(alwaysRun = true)
    public void afterClass() {
        DriverFactory.quitDriver();
    }

    @AfterMethod
    public void attachScreenshotOnFailure(org.testng.ITestResult result) {
        if (result.getStatus() == org.testng.ITestResult.FAILURE) {
            takeScreenshot(((WebDriver) DriverFactory.getDriver()));
        }
    }

    @Attachment(value = "Failure Screenshot", type = "image/png")
    public byte[] takeScreenshot(WebDriver driver) {
        return ((TakesScreenshot)driver).getScreenshotAs(OutputType.BYTES);
    }
}
