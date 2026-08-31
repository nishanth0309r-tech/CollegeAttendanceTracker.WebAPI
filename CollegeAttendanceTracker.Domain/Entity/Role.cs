using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeAttendanceTracker.Domain.Entity
{
    public class Role
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; } = string.Empty; // Admin, Staff, Student
        public string Description { get; set; } = string.Empty;

        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
