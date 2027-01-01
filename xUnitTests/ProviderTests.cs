using BackendApi.Controllers;
using BackendApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Tests;

[Collection("Database")]
public class ProviderTests
{
    [Fact]
    public async Task GetProviders_ReturnsTenProviders()
    {
        await using var context = await TestDb.connectAsync();
        var controller = new ProvidersController(context);

        var result = await controller.GetProviders();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var providers = Assert.IsType<List<ProviderDto>>(ok.Value);
        Assert.Equal(10, providers.Count);
    }

    [Fact]
    public async Task GetProviderInfo_ExistingNpi_ReturnsProvider()
    {
        await using var context = await TestDb.connectAsync();
        var controller = new ProvidersController(context);

        var result = await controller.GetProviderInfo("1023011046");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var provider = Assert.IsType<ProviderDto>(ok.Value);
        Assert.Equal("1023011046", provider.Npi);
        Assert.Equal("DOVE", provider.LastName);
    }

    [Fact]
    public async Task GetProviderInfo_MissingNpi_Returns404()
    {
        await using var context = await TestDb.connectAsync();
        var controller = new ProvidersController(context);

        var result = await controller.GetProviderInfo("0000000000");

        Assert.IsType<NotFoundResult>(result.Result);
    }
}