using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeAttendanceTracker.Domain.Entity
{
    public class UserDetails
    {
        public int Id { get; set; }
        public int UserID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public DateTime? DOB { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int? Year { get; set; }

        public User User { get; set; } = null!;
    }
}
