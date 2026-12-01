using System;
using System.Collections.Generic;

namespace RealEstate.Models;

public partial class Favorite
{
    public int Id { get; set; }

    public int AccountId { get; set; }

    public int PropertyId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Account Account { get; set; } = null!;

    public virtual Property Property { get; set; } = null!;
}
