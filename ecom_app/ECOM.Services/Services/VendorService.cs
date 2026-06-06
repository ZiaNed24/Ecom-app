using AutoMapper;
using ECOM.DbServices.Entities;
using ECOM.Dtos.RequestDtos;
using ECOM.Dtos.ResponseDtos;
using ECOM.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECOM.Services.Services
{
    public class VendorService : IVendorService
    {
        private readonly EcomDbContext _context;
        private readonly IMapper _mapper;

        public VendorService(EcomDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<VendorResponseDto>> GetVendors()
        {
            var vendors = await _context.Vendors
                .Include(x => x.User)
                .Include(x => x.VendorAddresses)
                .ToListAsync();

            return _mapper.Map<List<VendorResponseDto>>(vendors);
        }

        public async Task<VendorResponseDto?> CreateVendor(CreateVendorDto createVendorDto)
        {
            var emailExists = await _context.Users.AnyAsync(x => x.Email == createVendorDto.Email);
            if (emailExists)
            {
                return null;
            }

            var vendorRole = await _context.Roles.FirstOrDefaultAsync(x => x.Name == "Vendor");
            if (vendorRole == null)
            {
                return null;
            }

            var user = _mapper.Map<User>(createVendorDto);
            user.RoleId = vendorRole.RoleId;

            var vendor = _mapper.Map<Vendor>(createVendorDto);
            user.Vendor = vendor;

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var createdVendor = await _context.Vendors
                .Include(x => x.User)
                .Include(x => x.VendorAddresses)
                .FirstOrDefaultAsync(x => x.VendorId == vendor.VendorId);

            return _mapper.Map<VendorResponseDto>(createdVendor);
        }

        public async Task<bool> UpdateVendorStatus(int VendorId, string Status)
        {
            var vendor = await _context.Vendors.FindAsync(VendorId);
            if (vendor == null)
            {
                return false;
            }

            vendor.Status = Status;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
