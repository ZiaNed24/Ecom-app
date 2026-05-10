using AutoMapper;
using ECOM.DbServices.Entities;
using ECOM.Dtos.RequestDtos;
using ECOM.Dtos.ResponseDtos;
using ECOM.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ECOM.Services.Services
{
    public class AdminService : IAdminService
    {
        private readonly EcomDbContext _context;
        private readonly IMapper _mapper;

        public AdminService(EcomDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<string> CreateUser(CreateUserDto dto)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (existingUser != null)
            {
                return "Email already exists";
            }

            var role = await _context.Roles
                .FirstOrDefaultAsync(x => x.RoleId == dto.RoleId);

            if (role == null)
            {
                return "Role not found";
            }

            var user = _mapper.Map<User>(dto);

            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return "User Created Successfully";
        }

        public async Task<List<UserResponseDto>> GetUsers()
        {
            var users = await _context.Users
                .Include(x => x.Role)
                .ToListAsync();

            return _mapper.Map<List<UserResponseDto>>(users);
        }

        public async Task<string> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return "User not found";
            }

            _context.Users.Remove(user);

            await _context.SaveChangesAsync();

            return "User Deleted Successfully";
        }
    }
}
