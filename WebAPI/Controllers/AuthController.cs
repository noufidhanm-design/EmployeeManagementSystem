using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Model.DTO;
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


        [HttpPost("Registration")]
        public async Task<IActionResult>AddRegister(RegisterDTO dto)
        {
         var result=   await _authService.RegisterAsyn(dto);
            if(!result)
         

                return BadRequest("Username or email already exists.");

                return Ok("Registration successful");
            }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var token = await _authService.LoginAsync(dto);

            if (token == null)
                return Unauthorized("Invalid username or password.");

            return Ok(new
            {
                message = "Login successful",
                token = token
            });
        }
        //[HttpPost("login")]
        //public async Task<IActionResult> Login(LoginDTO login)
        //{
        //    var result = await _authService.LoginAsync(login);

        //    if (!result)
        //    {
        //        return Unauthorized("Invalid username or password");
        //    }

        //    return Ok("Login successful");
        //}
    }
    }
