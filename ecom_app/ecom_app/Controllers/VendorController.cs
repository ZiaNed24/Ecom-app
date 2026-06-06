using ECOM.Dtos.RequestDtos;
using ECOM.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECOM.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VendorController : ControllerBase
    {
        private readonly IVendorService _vendorService;

        public VendorController(IVendorService vendorService)
        {
            _vendorService = vendorService;
        }

        [HttpGet]
        public async Task<IActionResult> GetVendors()
        {
            var result = await _vendorService.GetVendors();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateVendor([FromBody] CreateVendorDto createVendorDto)
        {
            var result = await _vendorService.CreateVendor(createVendorDto);

            if (result == null)
            {
                return BadRequest("Email already exists or Vendor role not found.");
            }

            return Ok(result);
        }

        [HttpPatch("update-vendor-status/{VendorId}")]
        public async Task<IActionResult> UpdateVendorStatus(int VendorId, [FromBody] string Status)
        {
            if (string.IsNullOrWhiteSpace(Status))
            {
                return BadRequest("Status cannot be empty.");
            }

            var result = await _vendorService.UpdateVendorStatus(VendorId, Status);

            if (!result)
            {
                return NotFound($"Vendor with User ID {VendorId} not found.");
            }

            return Ok(new { message = "Status updated successfully", currentStatus = Status });
        }
    }
}
