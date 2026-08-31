using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeAttendanceTracker.Application.Dtos
{
    public class LoginDto
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
