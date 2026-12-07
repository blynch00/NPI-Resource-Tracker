
using System;
using BackendApi.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
namespace BackendApi.Tests;

public static class TestDb
{
    public static AppDbContext Create()
    {
        var connection = new SqliteConnection("Data source=:memory:");
        connection.Open();
    
        var dbOptions = new DbContextOptionsBuilder<AppDbContext>()
        .UseSqlite(connection)
        .Options;

        var context = new AppDbContext(dbOptions);
        context.Database.EnsureCreated();   // builds the tables from your model
        return context;
    }

}
