using System;
using System.Collections.Generic;

namespace RealEstate.Models;

public partial class OrderDetail
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int PropertyId { get; set; }

    public string PropertyName { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal? FinalPrice { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Property Property { get; set; } = null!;
}
