using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class AuthController: ControllerBase
{
    private readonly AuthService _authService;
    private readonly TokenService _tokenService;

    public AuthController(AuthService authService, TokenService tokenService) {
        _authService = authService;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public IActionResult Register([FromBody] User user)
    {
        var isEmailValid = InputSanitizer.IsValidEmail(user.Email);
        
        if(!isEmailValid) return BadRequest("Invalid username or email!");

        _authService.Register(password: user.Password, email: InputSanitizer.SanitizeString(user.Email), role: user.Role);

        return Ok("Success");
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] User user)
    {
        User result = _authService.Login(username: user.Email, password: user.Password);
        if(result != null)
        {
            var token = _tokenService.GenerateAccessToken(result.Email, user.Role);
            return Ok(new
            {
                token = token
            });
        }
        return BadRequest("Invalid request");
    }


    
}