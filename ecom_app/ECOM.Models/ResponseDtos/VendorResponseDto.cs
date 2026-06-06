using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOM.Dtos.ResponseDtos
{
    public class VendorResponseDto
    {
        public int VendorId { get; set; }

        public string BusinessName { get; set; } = null!;

        public string Status { get; set; } = null!;

        // User Data
        public string UserName { get; set; } = null!;

        public string Email { get; set; } = null!;
        public string? City { get; set; }

        public string? Country { get; set; }
    }
}
