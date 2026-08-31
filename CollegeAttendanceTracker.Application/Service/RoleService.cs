using AutoMapper;
using CollegeAttendanceTracker.Application.Dtos;
using CollegeAttendanceTracker.Application.ServiceInterface;
using CollegeAttendanceTracker.Domain.Entity;
using CollegeAttendanceTracker.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeAttendanceTracker.Application.Service
{
    public class RoleService : IRoleService
    {
        private readonly IGenericRepository<Role> roleRepository;
        private readonly IMapper mapper;

        public RoleService(IGenericRepository<Role> roleRepository, IMapper mapper) 
        {
            this.roleRepository = roleRepository;
            this.mapper = mapper;
        }
        public async Task<RoleDto> AddAsync(RoleDto dto)
        {
            var entity = mapper.Map<Role>(dto);
            await roleRepository.AddAsync(entity);
            await roleRepository.SaveChangesAsync();
            return mapper.Map<RoleDto>(entity);
        }
    }
}
