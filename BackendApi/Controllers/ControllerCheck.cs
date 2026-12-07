using Microsoft.AspNetCore.Mvc;


namespace BackendApi.Controllers;

[ApiController]
[Route("api/checks")]
public class CheckController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok("Correct check!");
}