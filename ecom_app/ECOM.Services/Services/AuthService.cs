using AutoMapper;
using ECOM.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECOM.Dtos.RequestDtos;
using ECOM.DbServices.Entities;
using Microsoft.EntityFrameworkCore;
namespace ECOM.Services.Services
{
    public class AuthService : IAuthService
    {
        private readonly EcomDbContext _context;
        private readonly IMapper _mapper;

        public AuthService(EcomDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<string> Register(RegisterDto dto)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (existingUser != null)
            {
                return "Email already exists";
            }

            var customerRole = await _context.Roles
                .FirstOrDefaultAsync(x => x.Name == "Customer");

            if (customerRole == null)
            {
                return "Customer role not found";
            }

            var user = _mapper.Map<User>(dto);

            user.RoleId = customerRole.RoleId;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return "Registered Successfully";
        }

        public async Task<string> Login(LoginDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x =>
                    x.Email == dto.Email &&
                    x.PasswordHash == dto.Password);

            if (user == null)
            {
                return "Invalid credentials";
            }

            return "Login Successful";
        }
    }
}
