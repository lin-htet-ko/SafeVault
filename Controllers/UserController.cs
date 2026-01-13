using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class UserController: ControllerBase
{
    [HttpGet]
    public IActionResult Index()
    {
        return Ok(new
        {
            code = 200,
            message = "You got user access"
        });
    }

    [HttpGet("dashboard")]
    [Authorize("Admin")]
    public IActionResult GetDashboardData()
    {
        return Ok("Wow!! you got dashboard access.");
    }
    
}