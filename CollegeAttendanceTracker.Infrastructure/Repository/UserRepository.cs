using CollegeAttendanceTracker.Domain.Entity;
using CollegeAttendanceTracker.Domain.Interface;
using CollegeAttendanceTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeAttendanceTracker.Infrastructure.Repository
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(CollegeDbContext context) : base(context) { }

        public async Task<User?> GetByUserNameAsync(string userName) =>
            await dbSet.Include(u => u.Role)
                        .FirstOrDefaultAsync(u => u.UserName == userName);

        public async Task<bool> UserNameExistsAsync(string userName) =>
            await dbSet.AnyAsync(u => u.UserName == userName);

        public async Task<bool> EmailExistsAsync(string email) =>
            await dbSet.AnyAsync(u => u.Email == email);

        public async Task<IEnumerable<User>> GetAllWithDetailsAsync()
        {
            return await dbSet.Include(u=>u.Role)
                .Include(u => u.UserDetails)
                .ToListAsync();
        }

        public async Task<User?> GetByIdWithDetailsAsync(int id)
        {
            return await dbSet.Include(u => u.Role)
                .Include(u => u.UserDetails)
                .FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}
