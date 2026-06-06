using AutoMapper;
using ECOM.DbServices.Entities;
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
    public class UserService : IUserService
    {
        private readonly EcomDbContext _context;
        private readonly IMapper _mapper;

        public UserService(EcomDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<UserResponseDto>> GetUsers()
        {
            var users = await _context.Users
                .Include(x => x.Role)
                .ToListAsync();

            return _mapper.Map<List<UserResponseDto>>(users);
        }
    }
}