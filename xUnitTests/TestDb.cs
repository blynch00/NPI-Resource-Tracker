using System.Configuration;
using BackendApi.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
namespace BackendApi.Tests;


// static class for database connection
public static class TestDb
{
    public static async Task<AppDbContext> connectAsync(){
        // get DB connection string from .env, coalesce to check non-null
        string? connection = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection") ?? throw new Exception("Environment Variable for DB was null.");

        // connect to DB via string
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseMySQL(connection)
            .Options;
        // Create new context given the options (using mySql)
        var context = new AppDbContext(options);
        // uses transactions to not make any db changes permanent
        await context.Database.BeginTransactionAsync();
        return context;
    }
    
    

}
