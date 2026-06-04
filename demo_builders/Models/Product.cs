using Avalonia.Media.Imaging;
using System;
using System.Collections.Generic;

namespace demo_builders.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string Article { get; set; } = null!;

    public string ProductName { get; set; } = null!;

    public string Unit { get; set; } = null!;

    public decimal Cost { get; set; }

    public int SupplierId { get; set; }

    public int ManufacturerId { get; set; }

    public int CategoryId { get; set; }

    public int Discount { get; set; }

    public int Count { get; set; }

    public string Description { get; set; } = null!;

    public string ImagePath { get; set; } = null!;

    public Bitmap Image { get
        {
            return new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/" + ImagePath);
        } }

    public string ColorForDiscount { get
        {
            if (Discount > 12)
            {
                return "#F4A460";
            }
            else
            {
                return "#DAA520";
            }
        } }

    public string ColorForCount { get
        {
            if (Count < 1)
            {
                return "LightBlue";
            }
            else
            {
                return "#DAA520";
            }
        } }

    public decimal Total
    {
        get
        {
            var a = Cost / 100;
            var b = Discount * a;
            var c = Cost - b;
            return (decimal)c;
        }
    }

    public virtual Category Category { get; set; } = null!;

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual Supplier Supplier { get; set; } = null!;
}
