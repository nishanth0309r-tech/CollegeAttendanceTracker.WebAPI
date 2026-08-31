using CollegeAttendanceTracker.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeAttendanceTracker.Domain.Interface
{
    public interface IUserRepository:IGenericRepository<User>
    {
        Task<User?> GetByUserNameAsync(string userName);
        Task<bool> UserNameExistsAsync(string userName);
        Task<bool> EmailExistsAsync(string email);
        Task<IEnumerable<User>> GetAllWithDetailsAsync();
        Task<User?> GetByIdWithDetailsAsync(int id);
    }
}
