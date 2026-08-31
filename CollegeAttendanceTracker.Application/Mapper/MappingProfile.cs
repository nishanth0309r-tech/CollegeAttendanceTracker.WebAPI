using AutoMapper;
using CollegeAttendanceTracker.Application.Dtos;
using CollegeAttendanceTracker.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeAttendanceTracker.Application.Mapper
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            // User <-> RegisterDto
            CreateMap<RegisterDto, User>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()) // hash separately, don't map raw password
                .ForMember(dest => dest.UserDetails, opt => opt.Ignore());

            CreateMap<User, UserDto>()
                .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role != null ? src.Role.RoleName : string.Empty))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.UserDetails != null ? src.UserDetails.FullName : string.Empty));

            // UserDetails
            CreateMap<RegisterDto, UserDetails>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.UserID, opt => opt.Ignore());

            // Attendance
            CreateMap<Attendance, AttendanceDto>().ReverseMap()
                .ForMember(dest => dest.AttendanceID, opt => opt.Ignore());

            //role
            CreateMap<RoleDto, Role>()
            .ForMember(dest => dest.RoleID, opt => opt.Ignore());
            CreateMap<Role, RoleDto>();
        }
    }
}
