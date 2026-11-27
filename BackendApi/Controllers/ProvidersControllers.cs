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
    public async Task<ActionResult<List<Provider>>> GetProviders()
    {
        return await context.Providers.ToListAsync();
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<Provider>> GetProviderInfo(string id)
    {
        var npi = await context.Providers.FindAsync(id);
        if (npi == null) return NotFound();
        return npi;
    }
}