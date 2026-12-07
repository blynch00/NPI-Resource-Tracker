using BackendApi.Application.Providers.Queries;
using BackendApi.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;


namespace BackendApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ProvidersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Provider>>> GetProviders()
    {
        return await mediator.Send(new GetProviderList.Query());
    }
    [HttpGet("{id}")] 
    public async Task<ActionResult<Provider>> GetProviderInfo(string id)
    {
        return await mediator.Send(new GetProviderInfo.Query{Npi = id});
    }
}