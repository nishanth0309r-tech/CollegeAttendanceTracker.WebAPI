using CollegeAttendanceTracker.Application.Dtos;
using CollegeAttendanceTracker.Application.ServiceInterface;

using Microsoft.AspNetCore.Mvc;

namespace CollegeAttendanceTracker.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CollegeController : ControllerBase
    {
        private readonly IAuthService authService;
        

        public CollegeController(IAuthService authService)
        {
            this.authService = authService;
            
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var (success, message) = await authService.RegisterAsync(dto);
            return success ? Ok(new { message }) : BadRequest(new { message });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var (success, message, result) = await authService.LoginAsync(dto);
            return success ? Ok(result) : Unauthorized(new { message });
        }
    }
}
