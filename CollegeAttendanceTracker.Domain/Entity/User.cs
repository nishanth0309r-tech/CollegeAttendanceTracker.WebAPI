using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CollegeAttendanceTracker.Domain.Entity
{
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int RoleID { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Role Role { get; set; } = null!;
        public UserDetails? UserDetails { get; set; }
        public ICollection<Attendance> AttendanceRecords { get; set; } = new List<Attendance>();
    }
}
