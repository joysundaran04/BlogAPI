using BlogWebAPI.DTO.USER;
using BlogWebAPI.Model;
using BlogWebAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BlogWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO user)
        {
            var result = await _userService.RegisterAsync(user);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO login)
        {
            var result = await _userService.LoginAsync(login.username, login.password);
            return Ok(result);
        }
    }
}
