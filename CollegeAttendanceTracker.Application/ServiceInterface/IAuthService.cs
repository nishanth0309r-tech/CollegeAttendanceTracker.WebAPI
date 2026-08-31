using CollegeAttendanceTracker.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeAttendanceTracker.Application.ServiceInterface
{
    public interface IAuthService
    {
        Task<(bool Success, string Message)> RegisterAsync(RegisterDto dto);
        Task<(bool Success, string Message, AuthResponseDto? Result)> LoginAsync(LoginDto dto);
    }
}
