using System;
using System.Collections.Generic;

namespace ECOM.DbServices.Entities;

public partial class Product
{
    public int ProductId { get; set; }

    public int VendorId { get; set; }

    public int CategoryId { get; set; }

    public string Name { get; set; } = null!;

    public decimal? Price { get; set; }

    public int? StockQuantity { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual Vendor Vendor { get; set; } = null!;
}
