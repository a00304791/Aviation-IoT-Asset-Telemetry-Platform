using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace IoTPlatform.IntegrationTests;

[TestClass]
public class DeviceAssetsApiTests
{
    [TestMethod]
    public async Task GetAll_ReturnsSuccessStatusCode()
    {
        using var factory = new CustomWebApplicationFactory();

        using var client = factory.CreateClient();

        await factory.InitializeDatabaseAsync();

        var response = await client.GetAsync("/api/DeviceAssets");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
    }
}
