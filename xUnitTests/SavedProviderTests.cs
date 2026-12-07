using System;
using BackendApi.Controllers;
using BackendApi.Models;
using BackendApi.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BackendApi.Tests;


public class SavedProviderTests
{

    [Fact]
    public async Task CreateRow_Valid_Returns201()
    {
        // Arrange- create database with a provider
        var context = TestDb.Create();
        context.Providers.Add (new () { Npi = "1972943470", FirstName = "JOHN",  LastName = "WILLIAMS", State = "CO" });
        await context.SaveChangesAsync();
        var controller = new SavedProvidersController(context);

        var request = new SavedRequest { Npi = "1972943470", UserId = "123", UserNote = "Test 1 for SavedRequest"};

        // Act - Call on database to create row
        var result = await controller.CreateSavedRow(request);

        // Assert - Test that the response back is equal 
        Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(1, context.SavedProviders.Count());
    }
}