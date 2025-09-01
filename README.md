
POM Dual Framework (Java + C#) - Interview-Ready Starter
------------------------------------------------------

This zip contains two projects:

1) JavaPOM - Maven + TestNG + Selenium + RestAssured + Cucumber + Allure
   Location: JavaPOM/

2) CSharpPOM - .NET 8 + NUnit + Selenium + RestSharp + SpecFlow
   Location: CSharpPOM/

How to run Java tests (locally):
 - Ensure JDK 17+ and Maven installed.
 - From repo root: mvn -f JavaPOM/pom.xml -Dheadless=true test

How to run C# tests (locally):
 - Ensure .NET 8 SDK installed.
 - From repo root: dotnet test CSharpPOM/CSharpPOM.csproj -c Release

Notes:
 - Projects are kept realistic and contain examples for positive/negative scenarios,
   API integration, data-driven approach (TestNG DataProvider / NUnit tests simplicity),
   page object design, driver factory, hooks, and CI samples.
