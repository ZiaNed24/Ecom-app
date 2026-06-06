using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOM.Dtos.RequestDtos
{
    public class CreateVendorDto
    {
        [Required]
        public string Name { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;

        [Required]
        public string BusinessName { get; set; } = null!;

        [Required]
        public string Status { get; set; } = null!;

        public string? City { get; set; }

        public string? Country { get; set; }
    }
}
