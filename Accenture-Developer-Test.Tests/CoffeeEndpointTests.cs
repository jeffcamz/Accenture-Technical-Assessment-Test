using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace Accenture_Developer_Test.Tests
{
    public class CoffeeEndpointTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private HttpClient _client;

        public CoffeeEndpointTests(WebApplicationFactory<Program> factory) 
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task BrewCoffee_FirstCall_Success()
        {
            var response = await _client.GetAsync("/brew-coffee");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var body = await response.Content.ReadAsStringAsync();
            Assert.Contains("message", body);
            Assert.Contains("prepared", body);
        }
    }
}
