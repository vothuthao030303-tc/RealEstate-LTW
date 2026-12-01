using System;
using System.Collections.Generic;

namespace RealEstate.Models;

public partial class Property
{
    public int Id { get; set; }

    public int CategoryId { get; set; }

    public string Name { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public decimal Area { get; set; }

    public string Address { get; set; } = null!;

    public string Province { get; set; } = null!;

    public string? District { get; set; }

    public string? Ward { get; set; }

    public int Bedrooms { get; set; }

    public int Bathrooms { get; set; }

    public int Floors { get; set; }

    public string? Direction { get; set; }

    public string? LegalStatus { get; set; }

    public string? Thumbnail { get; set; }

    public byte Status { get; set; }

    public bool IsFeatured { get; set; }

    public int ViewCount { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<CartDetail> CartDetails { get; set; } = new List<CartDetail>();

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual ICollection<PropertyImage> PropertyImages { get; set; } = new List<PropertyImage>();

    public virtual ICollection<Amenity> Amenities { get; set; } = new List<Amenity>();

    public virtual ICollection<Promotion> Promotions { get; set; } = new List<Promotion>();
}
