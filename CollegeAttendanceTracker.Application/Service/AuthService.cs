using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using CollegeAttendanceTracker.Application.Dtos;
using CollegeAttendanceTracker.Application.ServiceInterface;
using CollegeAttendanceTracker.Domain.Entity;
using CollegeAttendanceTracker.Domain.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;


namespace CollegeAttendanceTracker.Application.Service
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository userRepository;
        private readonly IConfiguration configuration;
        private readonly IMapper mapper;

        public AuthService(IUserRepository userRepository, IConfiguration configuration,IMapper mapper)
        {
            this.userRepository = userRepository;
            this.configuration = configuration;
            this.mapper = mapper;
        }

        public async Task<(bool Success, string Message)> RegisterAsync(RegisterDto dto)
        {
            if (await userRepository.UserNameExistsAsync(dto.UserName))
                return (false, "Username already taken.");
            if (await userRepository.EmailExistsAsync(dto.Email))
                return (false, "Email already registered.");

            var user = new User
            {


                UserName = dto.UserName,
                Email = dto.Email,
                RoleID = dto.RoleID,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                CreatedAt = DateTime.UtcNow,
                UserDetails = new UserDetails { FullName = dto.FullName }
            };

            await userRepository.AddAsync(user);
            await userRepository.SaveChangesAsync();
            return (true, "Registration successful.");
        }

        
        public async Task<(bool Success, string Message, AuthResponseDto? Result)> LoginAsync(LoginDto dto)
        {
            var user = await userRepository.GetByUserNameAsync(dto.UserName);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return (false, "Invalid username or password.", null);

            var result = GenerateJwtToken(user);
            return (true, "Login successful.", result);
        }

        private AuthResponseDto GenerateJwtToken(User user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.UserName),
                new(ClaimTypes.Role, user.Role.RoleName)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiration = DateTime.UtcNow.AddHours(double.Parse(configuration["Jwt:ExpiryHours"] ?? "8"));

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: expiration,
                signingCredentials: creds);

            return new AuthResponseDto
            {
                UserId = user.Id,
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                UserName = user.UserName,
                Role = user.Role.RoleName,
                Expiration = expiration
            };
        }
    }
}