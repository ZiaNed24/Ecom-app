using System;
using System.Collections.Generic;

namespace ECOM.DbServices.Entities;

public partial class VendorAddress
{
    public int AddressId { get; set; }

    public int VendorId { get; set; }

    public string? City { get; set; }

    public string? Country { get; set; }

    public virtual Vendor Vendor { get; set; } = null!;
}
