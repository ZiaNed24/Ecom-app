using System;
using System.Collections.Generic;

namespace ECOM.DbServices.Entities;

public partial class Vendor
{
    public int VendorId { get; set; }

    public int UserId { get; set; }

    public string BusinessName { get; set; } = null!;

    public string Status { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual User User { get; set; } = null!;

    public virtual ICollection<VendorAddress> VendorAddresses { get; set; } = new List<VendorAddress>();

    public virtual ICollection<VendorOrder> VendorOrders { get; set; } = new List<VendorOrder>();
}
