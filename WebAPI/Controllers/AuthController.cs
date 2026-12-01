using Microsoft.AspNetCore.Mvc;
using WebAPI.Model.Entities;
using WebAPI.Service;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(Login login)
        {
            var result = await _authService.LoginAsync(login);

            return Ok(result);
        }
    }
}