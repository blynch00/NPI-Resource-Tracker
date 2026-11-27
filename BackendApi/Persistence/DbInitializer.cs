using System;
using BackendApi.Models;
namespace BackendApi.Persistence;

public class DbInit
{
    public static async Task SeedData (AppDbContext context)
    {
        if (context.Providers.Any()) return;

        var providers = new List<Provider>
        {
            new () { Npi = "1952417057", FirstName = "DEBRA", LastName = "EDELSON",  State = "CO" },
            new () { Npi = "1972943470", FirstName = "JOHN",  LastName = "WILLIAMS", State = "CO" },
            new () { Npi = "1679576722", FirstName = "DAVID", LastName = "WIEBE",    State = "NE" },
        };

        await context.Providers.AddRangeAsync(providers);
        await context.SaveChangesAsync();
            }
}