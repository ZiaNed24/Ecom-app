using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECOM.Dtos.RequestDtos;
using ECOM.DbServices.Entities;
namespace ECOM.Services.Interfaces
{
    public interface IAuthService
    {
        Task<string> Register(RegisterDto dto);

        Task<string> Login(LoginDto dto);
    }
}
