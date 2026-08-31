using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeAttendanceTracker.Application.Dtos
{
    public class RoleDto
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
