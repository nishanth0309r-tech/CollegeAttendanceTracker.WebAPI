using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CollegeAttendanceTracker.Application.Dtos
{
    public class UpdateUserDto
    {
     
            public string UserName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email is required.")]
            [EmailAddress(ErrorMessage = "Enter a valid email address.")]
            public string Email { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public int RoleID { get; set; }
        
    }
}

