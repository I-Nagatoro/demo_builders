using System;
using System.Collections.Generic;

namespace demo_builders.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public DateOnly DateOrder { get; set; }

    public DateOnly DateDelivery { get; set; }

    public int PvzId { get; set; }

    public int UserId { get; set; }

    public string Code { get; set; } = null!;

    public int StatusId { get; set; }

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual Pvz Pvz { get; set; } = null!;

    public virtual Status Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
