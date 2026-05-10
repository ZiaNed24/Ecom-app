using ECOM.DbServices.Entities;
using ECOM.Dtos.RequestDtos;
using ECOM.Dtos.ResponseDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ECOM.Services.Interfaces
{
    public interface IAdminService
    {
        Task<string> CreateUser(CreateUserDto dto);

        Task<List<UserResponseDto>> GetUsers();

        Task<string> DeleteUser(int id);
    }
}
