
package com.example.tests;

import io.cucumber.testng.AbstractTestNGCucumberTests;
import io.cucumber.testng.CucumberOptions;

@CucumberOptions(features = "src/test/resources/features", glue = {"com.example.tests.steps"}, plugin = {"pretty"})
public class CucumberTestRunner extends AbstractTestNGCucumberTests {}
