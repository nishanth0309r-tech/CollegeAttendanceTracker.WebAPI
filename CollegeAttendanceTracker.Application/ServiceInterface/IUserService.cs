using CollegeAttendanceTracker.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeAttendanceTracker.Application.ServiceInterface
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllUsersAsync(string callerRole);
        Task<UserDto?> GetCurrentUserAsync(int id);
        Task<UserDto?> GetByIdAsync(int id);
        Task<bool> UpdateUserAsync(int id, UpdateUserDto dto);
        Task<(bool Success, string Message)> DeleteUserAsync(int id);
       
    }
}
