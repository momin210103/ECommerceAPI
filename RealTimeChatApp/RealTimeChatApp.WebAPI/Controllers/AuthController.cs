using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RealTimeChatApp.Application.DTOs;
using RealTimeChatApp.Application.Services;
using RealTimeChatApp.Application.Interfaces;




namespace RealTimeChatApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController: ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var res = await _auth.RegisterAsync(dto);
            if (!res.Success) return BadRequest(new { message = res.Error });
            return Ok(new { token = res.Token });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var res = await _auth.LoginAsync(dto);
            if (!res.Success) return BadRequest(new { message = res.Error });
            return Ok(new { token = res.Token });
        }
    }
}
