using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using UserAuthentication.Models;
using UserAuthentication.Services.Interfaces;

namespace UserAuthentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserAuthenticationController : ControllerBase
    {
        private readonly IAuthService _authService;

        public UserAuthenticationController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet("hello")]
        [EnableRateLimiting("HelloLimiter")]
        public IActionResult Hello()
        {
            return Ok(new { message = "Hello World!" });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.RegisterAsync(model);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            if (model == null)
                return BadRequest("Invalid login request!");

            var result = await _authService.LoginAsync(model);

            if (string.IsNullOrWhiteSpace(result) || result.StartsWith("Invalid"))
                return Unauthorized(result);

            return Ok(new
            {
                message = "Login successful",
                token = result
            });
        }
    }
}
