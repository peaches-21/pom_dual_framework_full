
using NUnit.Framework;
using RestSharp;

namespace CSharpPOM.Tests
{
    public class ApiTests
    {
        [Test]
        public void SampleGetCall()
        {
            var baseUrl = System.Text.Json.JsonDocument.Parse(System.IO.File.ReadAllText("appsettings.json")).RootElement.GetProperty("ApiBase").GetString();
            var client = new RestClient(baseUrl);
            var request = new RestRequest("/posts/1", Method.Get);
            var response = client.Execute(request);
            Assert.That(response.IsSuccessful);
            Assert.That(response.Content.Length > 0);
        }
    }
}
