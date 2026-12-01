using System;
using System.Collections.Generic;

namespace RealEstate.Models;

public partial class CartDetail
{
    public int Id { get; set; }

    public int CartId { get; set; }

    public int PropertyId { get; set; }

    public DateTime AddedAt { get; set; }

    public virtual Cart Cart { get; set; } = null!;

    public virtual Property Property { get; set; } = null!;
}
