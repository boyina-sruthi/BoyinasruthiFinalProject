using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RentAPlace.Mvc.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HomeApiController : ControllerBase
{
    
    [HttpGet("ping")]
    [AllowAnonymous] 
    public IActionResult Ping()
    {
        return Ok(new { message = "API is working", time = DateTime.UtcNow });
    }

    
    [HttpGet("secure-ping")]
    [Authorize] 
    public IActionResult SecurePing()
    {
        return Ok(new { message = "Secure API is working", time = DateTime.UtcNow });
    }
    [HttpGet("access-denied")]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return Unauthorized(new { message = "Access Denied. You are not authorized to view this API." });
    }

}
