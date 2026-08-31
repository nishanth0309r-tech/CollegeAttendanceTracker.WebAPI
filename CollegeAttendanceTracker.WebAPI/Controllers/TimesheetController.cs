using CollegeAttendanceTracker.Application.ServiceInterface;
using CollegeAttendanceTracker.Domain.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CollegeAttendanceTracker.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Staff,Student")]
    public class TimesheetController : ControllerBase
    {
        private readonly IAttendanceService attendanceService;

        public TimesheetController(IAttendanceService attendanceService)
        {
            this.attendanceService = attendanceService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var records = await attendanceService.GetAllAsync();
            return Ok(records);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var record = await attendanceService.GetByIdAsync(id);
            return record == null ? NotFound() : Ok(record);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Staff")] // students can only view/activate, not record entries
        public async Task<IActionResult> Add(AttendanceDto dto)
        {
            var result = await attendanceService.AddAsync(dto);
            return Ok(result);
        }
    }
}
