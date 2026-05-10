using AutoMapper;
using ECOM.DbServices.Entities;
using ECOM.Dtos.RequestDtos;
using ECOM.Dtos.ResponseDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace ECOM.Services.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
           
            CreateMap<User, UserResponseDto>()
                .ForMember(dest => dest.Id,
                    opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.RoleName,
                    opt => opt.MapFrom(src => src.Role.Name));

           
            CreateMap<CreateUserDto, User>()
                .ForMember(dest => dest.PasswordHash,
                    opt => opt.MapFrom(src => src.Password));

            CreateMap<RegisterDto, User>()
                .ForMember(dest => dest.PasswordHash,
                    opt => opt.MapFrom(src => src.Password));

        }
    }
    
}
