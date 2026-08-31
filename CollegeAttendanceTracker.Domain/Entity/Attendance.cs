using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeAttendanceTracker.Domain.Entity
{
    public class Attendance
    {
        public int AttendanceID { get; set; }
        public int UserID { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } = string.Empty; // Present, Absent, Late
        public string Course { get; set; } = string.Empty;
        public int RecordedBy { get; set; }

        public User User { get; set; } = null!;
        public User RecordedByUser { get; set; } = null!;
    }
}
