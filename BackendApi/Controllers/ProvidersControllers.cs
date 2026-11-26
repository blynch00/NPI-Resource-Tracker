using Microsoft.AspNetCore.Mvc;


namespace BackendApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ProvidersController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok("This is the provider route!");

}