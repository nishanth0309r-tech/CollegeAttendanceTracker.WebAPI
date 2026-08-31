using AutoMapper;
using CollegeAttendanceTracker.Application.Dtos;
using CollegeAttendanceTracker.Application.ServiceInterface;
using CollegeAttendanceTracker.Domain.Entity;
using CollegeAttendanceTracker.Domain.Interface;

namespace CollegeAttendanceTracker.Application.Service
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IGenericRepository<Attendance> attendanceRepository;
        private readonly IMapper mapper;

        public AttendanceService(IGenericRepository<Attendance> attendanceRepository, IMapper mapper)
        {
            this.attendanceRepository = attendanceRepository;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<AttendanceDto>> GetAllAsync()
        {
            var records = await attendanceRepository.GetAllAsync();
            return mapper.Map<IEnumerable<AttendanceDto>>(records);
        }

        public async Task<AttendanceDto?> GetByIdAsync(int id)
        {
            var record = await attendanceRepository.GetByIdAsync(id);
            return record == null ? null : mapper.Map<AttendanceDto>(record);
        }

        public async Task<AttendanceDto> AddAsync(AttendanceDto dto)
        {
            var entity = mapper.Map<Attendance>(dto);
            await attendanceRepository.AddAsync(entity);
            await attendanceRepository.SaveChangesAsync();
            return mapper.Map<AttendanceDto>(entity);
        }
    }
}