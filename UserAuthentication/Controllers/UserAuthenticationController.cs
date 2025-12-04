using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result= await _authService.RegisterAsync(model);
                return Ok(result);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost ("Login")]
        public async Task <IActionResult> Login([FromBody] LoginViewModel model)
        {
            if(model==null)
            {
                return BadRequest("Invalid Log in Request!");
            }
            var result= await _authService.LoginAsync(model);
            if(string.IsNullOrWhiteSpace(result) || result.StartsWith("Invalid"))
            {
                return Unauthorized(result);
            }
            return Ok(new
            {
                message = "Login successful",
                token = result
            });
        }
    }
}
