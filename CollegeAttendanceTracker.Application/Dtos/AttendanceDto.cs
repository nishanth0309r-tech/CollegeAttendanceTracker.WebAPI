using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeAttendanceTracker.Domain.Entity
{
    public class AttendanceDto
    {
        public int AttendanceID { get; set; }
        public int UserID { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Course { get; set; } = string.Empty;
        public int RecordedBy { get; set; }
    }
}
