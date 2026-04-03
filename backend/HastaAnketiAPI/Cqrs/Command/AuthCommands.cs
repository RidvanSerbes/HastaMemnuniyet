using HastaAnketiAPI.Data;
using HastaAnketiAPI.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HastaAnketiAPI.Cqrs.Command
{
    public record LoginPatientCommand(string NationalId, string Password) : IRequest<LoginResponseDto?>;
    public record LoginDoctorCommand(string FullName, string Password) : IRequest<LoginResponseDto?>;

    public class LoginPatientCommandHandler : IRequestHandler<LoginPatientCommand, LoginResponseDto?>
    {
        private readonly HospitalDbContext _context;
        private readonly IConfiguration _config;

        public LoginPatientCommandHandler(HospitalDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<LoginResponseDto?> Handle(LoginPatientCommand request, CancellationToken cancellationToken)
        {
            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.NationalId == request.NationalId && p.Password == request.Password, cancellationToken);

            if (patient is null) return null;

            return GenerateToken(patient.Id, patient.FullName, "Patient");
        }

        private LoginResponseDto GenerateToken(int id, string fullName, string role)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expireMinutes = int.Parse(_config["Jwt:ExpireMinutes"] ?? "60");
            var expiresAt = DateTime.UtcNow.AddMinutes(expireMinutes);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                new Claim(ClaimTypes.Name, fullName),
                new Claim(ClaimTypes.Role, role)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: expiresAt,
                signingCredentials: creds
            );

            return new LoginResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Role = role,
                UserId = id,
                FullName = fullName,
                ExpiresAt = expiresAt
            };
        }
    }

    public class LoginDoctorCommandHandler : IRequestHandler<LoginDoctorCommand, LoginResponseDto?>
    {
        private readonly HospitalDbContext _context;
        private readonly IConfiguration _config;

        public LoginDoctorCommandHandler(HospitalDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<LoginResponseDto?> Handle(LoginDoctorCommand request, CancellationToken cancellationToken)
        {
            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.FullName == request.FullName && d.Password == request.Password, cancellationToken);

            if (doctor is null) return null;

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expireMinutes = int.Parse(_config["Jwt:ExpireMinutes"] ?? "60");
            var expiresAt = DateTime.UtcNow.AddMinutes(expireMinutes);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, doctor.Id.ToString()),
                new Claim(ClaimTypes.Name, doctor.FullName),
                new Claim(ClaimTypes.Role, "Doctor")
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: expiresAt,
                signingCredentials: creds
            );

            return new LoginResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Role = "Doctor",
                UserId = doctor.Id,
                FullName = doctor.FullName,
                ExpiresAt = expiresAt
            };
        }
    }
}
