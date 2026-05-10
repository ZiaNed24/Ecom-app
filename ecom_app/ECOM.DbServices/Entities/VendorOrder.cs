using System;
using System.Collections.Generic;

namespace ECOM.DbServices.Entities;

public partial class VendorOrder
{
    public int VendorOrderId { get; set; }

    public int OrderId { get; set; }

    public int VendorId { get; set; }

    public string? Status { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();

    public virtual Vendor Vendor { get; set; } = null!;
}
