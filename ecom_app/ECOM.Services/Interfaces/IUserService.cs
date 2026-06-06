using ECOM.Dtos.ResponseDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOM.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserResponseDto>> GetUsers();
    }
}
