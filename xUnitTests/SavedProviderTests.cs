using BackendApi.Controllers;
using BackendApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Tests;

[Collection("Database")]
public class SavedProviderTests
{
    [Fact]
    public async Task GetSavedTable_ReturnsAllSavedRows()
    {
        await using var context = await TestDb.connectAsync();
        var controller = new SavedProvidersController(context);

        var result = await controller.GetSavedTable();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var saved = Assert.IsType<List<SavedProviderDto>>(ok.Value);
        Assert.Equal(3, saved.Count);
        Assert.Equal("DOVE", saved[0].Provider.LastName);
        Assert.Equal("ALLEN", saved[1].Provider.LastName);
        Assert.Equal("HUTSON", saved[2].Provider.LastName);
    }

    [Fact]
    public async Task GetSavedRow_SavedByUser_ReturnsRow()
    {
        await using var context = await TestDb.connectAsync();
        var controller = new SavedProvidersController(context);

        var result = await controller.GetSavedRow("1023011046", 1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var saved = Assert.IsType<SavedProviderDto>(ok.Value);
        Assert.Equal("DOVE", saved.Provider.LastName);
    }

    [Fact]
    public async Task GetSavedRow_SavedByAnotherUser_Returns404()
    {
        await using var context = await TestDb.connectAsync();
        var controller = new SavedProvidersController(context);

        var result = await controller.GetSavedRow("1023011046", 2);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task CreateSavedRow_Valid_Returns201AndSavesRow()
    {
        await using var context = await TestDb.connectAsync();
        var controller = new SavedProvidersController(context);
        var request = new SavedRequest { ProviderNpi = "1023011046", UserId = 3 };

        var result = await controller.CreateSavedRow(request);

        Assert.IsType<CreatedAtActionResult>(result.Result);
        var count = await context.SavedProviders.CountAsync(s => s.UserId == 3);
        Assert.Equal(1, count);
    }

    [Fact]
    public async Task CreateSavedRow_Duplicate_Returns409()
    {
        await using var context = await TestDb.connectAsync();
        var controller = new SavedProvidersController(context);
        var request = new SavedRequest { ProviderNpi = "1023011046", UserId = 1 };

        var result = await controller.CreateSavedRow(request);

        Assert.IsType<ConflictObjectResult>(result.Result);
        var count = await context.SavedProviders.CountAsync(s => s.UserId == 1);
        Assert.Equal(2, count);
    }

    [Fact]
    public async Task CreateSavedRow_MissingProvider_Returns404()
    {
        await using var context = await TestDb.connectAsync();
        var controller = new SavedProvidersController(context);
        var request = new SavedRequest { ProviderNpi = "0000000000", UserId = 1 };

        var result = await controller.CreateSavedRow(request);

        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task DeleteSavedRow_SavedByUser_Returns204AndRemovesRow()
    {
        await using var context = await TestDb.connectAsync();
        var controller = new SavedProvidersController(context);

        var result = await controller.DeleteSavedRow("1023011046", 1);

        Assert.IsType<NoContentResult>(result);
        var exists = await context.SavedProviders
            .AnyAsync(s => s.ProviderNpi == "1023011046" && s.UserId == 1);
        Assert.False(exists);
    }

    [Fact]
    public async Task DeleteSavedRow_SavedByAnotherUser_Returns404AndKeepsRow()
    {
        await using var context = await TestDb.connectAsync();
        var controller = new SavedProvidersController(context);

        var result = await controller.DeleteSavedRow("1023011046", 2);

        Assert.IsType<NotFoundObjectResult>(result);
        var exists = await context.SavedProviders
            .AnyAsync(s => s.ProviderNpi == "1023011046" && s.UserId == 1);
        Assert.True(exists);
    }
}