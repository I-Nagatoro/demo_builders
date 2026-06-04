using System;
using System.Collections.Generic;

namespace demo_builders.Models;

public partial class Pvz
{
    public int PvzId { get; set; }

    public string PvzAddress { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
