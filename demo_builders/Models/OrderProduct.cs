using System;
using System.Collections.Generic;

namespace demo_builders.Models;

public partial class OrderProduct
{
    public int OrderProductsId { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public int Count { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
