using BackendApi.Models;
using BackendApi.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ProvidersController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProviderDto>>> GetProviders()
    {
        var providers = await context.Providers
            .Take(10)
            .Select(p => new ProviderDto
            {
                Npi = p.Npi,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Credential = p.Credential,
                TaxonomyCode = p.TaxonomyCode,
                Specialty = p.Specialty,
                City = p.City,
                State = p.State,
                PostalCode = p.PostalCode,
                Phone = p.Phone
            })
            .ToListAsync();

        return Ok(providers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProviderDto>> GetProviderInfo(string id)
    {
        var provider = await context.Providers
            .Where(p => p.Npi == id)
            .Select(p => new ProviderDto
            {
                Npi = p.Npi,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Credential = p.Credential,
                TaxonomyCode = p.TaxonomyCode,
                Specialty = p.Specialty,
                City = p.City,
                State = p.State,
                PostalCode = p.PostalCode,
                Phone = p.Phone
            })
            .FirstOrDefaultAsync();

        if (provider == null) return NotFound();
        return Ok(provider);
    }
}