using CollegeAttendanceTracker.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeAttendanceTracker.Application.ServiceInterface
{
    public interface IAttendanceService
    {
        Task<IEnumerable<AttendanceDto>> GetAllAsync();
        Task<AttendanceDto?> GetByIdAsync(int id);
        Task<AttendanceDto> AddAsync(AttendanceDto dto);
    }
}
