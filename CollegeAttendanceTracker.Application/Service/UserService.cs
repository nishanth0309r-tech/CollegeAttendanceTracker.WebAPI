using AutoMapper;
using CollegeAttendanceTracker.Application.Dtos;
using CollegeAttendanceTracker.Application.ServiceInterface;
using CollegeAttendanceTracker.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace CollegeAttendanceTracker.Application.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository userRepository;
        private readonly IMapper mapper;

        public UserService(IUserRepository userRepository,IMapper mapper)
        {
            this.userRepository = userRepository;
            this.mapper = mapper;
        }

        public async Task<(bool Success, string Message)> DeleteUserAsync(int id)
        {
            var user = await userRepository.GetByIdAsync(id);
            if (user == null) return (false, "User not found.");

            userRepository.Remove(user);

            try
            {
                var success = await userRepository.SaveChangesAsync();
                return (success, success ? "User deleted." : "Delete failed.");
            }
            catch (DbUpdateException)
            {
                return (false, "Cannot delete this user — they have existing attendance records (either their own attendance history, or entries they recorded for others). Reassign or remove those records first.");
            }
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync(string callerRole)
        {
            var users = await userRepository.GetAllWithDetailsAsync();

            var dtos= mapper.Map<IEnumerable<UserDto>>(users);

            if (callerRole == "Staff")
                dtos = dtos.Where(u => u.RoleName != "Admin");

            return dtos;
        }

       

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await userRepository.GetByIdWithDetailsAsync(id);
            return user == null ? null : mapper.Map<UserDto>(user);
        }

        public async Task<UserDto?> GetCurrentUserAsync(int id)
        {
            var user = await userRepository.GetByIdWithDetailsAsync(id);
            return user == null ? null : mapper.Map<UserDto>(user);
        }

        public async Task<bool> UpdateUserAsync(int id, UpdateUserDto dto)
        {
            var user = await userRepository.GetByIdWithDetailsAsync(id);
            if (user == null) return false;

            user.UserName = dto.UserName;
            user.Email = dto.Email;
            user.RoleID = dto.RoleID;
            if (user.UserDetails != null)
                user.UserDetails.FullName = dto.FullName;

            userRepository.Update(user);
            return await userRepository.SaveChangesAsync();
        }
    }
}
