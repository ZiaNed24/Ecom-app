using System;
using System.Collections.Generic;

namespace ECOM.DbServices.Entities;

public partial class Shipment
{
    public int ShipmentId { get; set; }

    public int VendorOrderId { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? Status { get; set; }

    public virtual VendorOrder VendorOrder { get; set; } = null!;
}
