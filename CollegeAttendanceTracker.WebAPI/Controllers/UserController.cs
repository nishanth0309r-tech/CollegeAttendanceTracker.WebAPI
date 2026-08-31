using CollegeAttendanceTracker.Application.Dtos;
using CollegeAttendanceTracker.Application.ServiceInterface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CollegeAttendanceTracker.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IAuthService authService;
        private readonly IRoleService roleService;
        private readonly IUserService userService;

        public UserController(IAuthService authService,IRoleService roleService,IUserService userService)
        {
            this.authService = authService;
            this.roleService = roleService;
            this.userService = userService;
        }

        [HttpPost("add")]
        [Authorize(Roles = "Admin,Staff")] // Admin + Staff can add users
        public async Task<IActionResult> AddUser(RegisterDto dto)
        {
            var (success, message) = await authService.RegisterAsync(dto);
            return success ? Ok(new { message }) : BadRequest(new { message });
        }

        [HttpPost("add-role")]
        [Authorize(Roles = "Admin")] // Admin only
        public async Task<IActionResult> AddRole(RoleDto dto)
        {
            var result = await roleService.AddAsync(dto);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> GetAll()
        {
            var callerRole = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
            var users = await userService.GetAllUsersAsync(callerRole);
            return Ok(users);
        }

        [HttpGet("me")]
        [Authorize(Roles = "Admin,Staff,Student")]
        public async Task<IActionResult> GetMe()
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idClaim, out var id)) return Unauthorized();

            var user = await userService.GetCurrentUserAsync(id);
            return user == null ? NotFound() : Ok(user);
        }


        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await userService.GetByIdAsync(id);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> Update(int id, UpdateUserDto dto)
        {
            var success = await userService.UpdateUserAsync(id, dto);
            return success ? Ok(new { message = "User updated." }) : NotFound();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> Delete(int id)
        {
            var (success, message) = await userService.DeleteUserAsync(id);
            return success ? Ok(new { message }) : BadRequest(new { message });
        }

        [HttpPut("me")]
        [Authorize(Roles = "Admin,Staff,Student")]
        public async Task<IActionResult> UpdateMe(UpdateUserDto dto)
        {
            var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(idClaim, out var id)) return Unauthorized();

            var success = await userService.UpdateUserAsync(id, dto);
            return success ? Ok(new { message = "Profile updated." }) : NotFound();
        }

    }
}
