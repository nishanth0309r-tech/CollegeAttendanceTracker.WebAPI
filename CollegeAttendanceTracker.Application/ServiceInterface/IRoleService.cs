using CollegeAttendanceTracker.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeAttendanceTracker.Application.ServiceInterface
{
    public interface IRoleService
    {
        Task<RoleDto> AddAsync(RoleDto dto);
    }
}
