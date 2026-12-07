using System;
using BackendApi.Models;
using Microsoft.EntityFrameworkCore;
namespace BackendApi.Persistence;

public class DbInit
{
    public static async Task SeedData (AppDbContext context)
    {
        await context.SavedProviders.ExecuteDeleteAsync();
        await context.Providers.ExecuteDeleteAsync();
            var providers = new List<Provider>
            {
                new () { Npi = "1952417057", FirstName = "DEBRA", LastName = "EDELSON",  State = "CO" },
                new () { Npi = "1972943470", FirstName = "JOHN",  LastName = "WILLIAMS", State = "CO" },
                new () { Npi = "1679576722", FirstName = "DAVID", LastName = "WIEBE",    State = "NE" },
            };

            await context.Providers.AddRangeAsync(providers);


            var savedtables = new List<SavedProvider>
            {
                new () {Npi = "1952417057", UserId = "1", UserNote = "My Doctor", Provider =providers[0]},
                new () {Npi = "1972943470", UserId = "2", UserNote = "Doctor 2", Provider =providers[1]},
                new () {Npi = "1679576722", UserId = "2", UserNote = "Doctor 3", Provider =providers[2]}
            };
        await context.SavedProviders.AddRangeAsync(savedtables);
        await context.SaveChangesAsync();
            }
}