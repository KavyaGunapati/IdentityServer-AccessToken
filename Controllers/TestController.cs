
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet]
    [Authorize] // Protect this endpoint
    public IActionResult Get()
    {
        return Ok(new { message = "You accessed a protected API!" });
    }
}

