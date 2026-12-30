using BackendApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Persistence;

public class DbInit
{
    public static async Task SeedData(AppDbContext context)
    {
        await context.SavedProviders.ExecuteDeleteAsync();
        await context.Providers.ExecuteDeleteAsync();

        var providers = new List<Provider>
        {
            new()
            {
                Npi = "1952417057",
                FirstName = "DEBRA",
                LastName = "EDELSON",
                Credential = "MD",
                TaxonomyCode = "2084P0800X",
                Specialty = "Psychiatry",
                City = "DENVER",
                State = "CO",
                PostalCode = "80202",
                Phone = "5555555555",
                UpdatedAt = DateTime.UtcNow
            },
            new()
            {
                Npi = "1972943470",
                FirstName = "JOHN",
                LastName = "WILLIAMS",
                Credential = "PMHNP",
                TaxonomyCode = "363LP0808X",
                Specialty = "Psychiatric/Mental Health Nurse Practitioner",
                City = "BOULDER",
                State = "CO",
                PostalCode = "80302",
                Phone = "5555555555",
                UpdatedAt = DateTime.UtcNow
            },
            new()
            {
                Npi = "1679576722",
                FirstName = "DAVID",
                LastName = "WIEBE",
                Credential = "LCSW",
                TaxonomyCode = "1041C0700X",
                Specialty = "Clinical Social Worker",
                City = "OMAHA",
                State = "NE",
                PostalCode = "68102",
                Phone = "5555555555",
                UpdatedAt = DateTime.UtcNow
            },
        };

        await context.Providers.AddRangeAsync(providers);

        var savedProviders = new List<SavedProvider>
        {
            new() { ProviderNpi = "1952417057", UserId = 1, Provider = providers[0] },
            new() { ProviderNpi = "1972943470", UserId = 2, Provider = providers[1] },
            new() { ProviderNpi = "1679576722", UserId = 2, Provider = providers[2] },
        };

        await context.SavedProviders.AddRangeAsync(savedProviders);
        await context.SaveChangesAsync();
    }
}
