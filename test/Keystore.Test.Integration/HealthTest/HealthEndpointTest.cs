using System.Net;
using FluentAssertions;
using Keystore.Infrastructure.Persistence.Context;
using Keystore.Test.Integration.Setup;

namespace Keystore.Test.Integration.HealthTest;

public class HealthEndpointTest(IntegrationTestFactory<Program, KeystoreDbContext> factory) : IntegrationTestBase(factory)
{
    [Theory]
    [InlineData("/health/live")]
    [InlineData("/health/ready")]
    public async Task Health_Should_Return_Healthy_Without_Authentication(string path)
    {
        var response = await Client.GetAsync(path);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync()).Should().Be("Healthy");
    }
}
