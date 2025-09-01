
package com.example.tests;

import io.restassured.RestAssured;
import io.restassured.response.Response;
import org.testng.Assert;
import org.testng.annotations.Test;

public class ApiUiIntegrationTest extends BaseTest {

    @Test
    public void sampleApiAndUiComparison() {
        String baseApi = com.example.utils.ConfigReader.get("api.base");
        Response r = RestAssured.get(baseApi + "/posts/1");
        Assert.assertEquals(r.getStatusCode(), 200);
        String title = r.jsonPath().getString("title");

        // Use an UI search page (placeholder) to check the title is present
        // In this sample framework, we just assert title length > 0
        Assert.assertNotNull(title);
        Assert.assertTrue(title.length() > 0);
    }
}
