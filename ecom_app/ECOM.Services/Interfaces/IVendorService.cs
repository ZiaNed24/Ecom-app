using ECOM.Dtos.RequestDtos;
using ECOM.Dtos.ResponseDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOM.Services.Interfaces
{
    public interface IVendorService
    {
        Task<List<VendorResponseDto>> GetVendors();
        Task<VendorResponseDto?> CreateVendor(CreateVendorDto createVendorDto);
        Task<bool> UpdateVendorStatus(int VendorId, string Status);
    }
}
