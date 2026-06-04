using System;
using System.Collections.Generic;

namespace demo_builders.Models;

public partial class User
{
    public int UserId { get; set; }

    public int RoleId { get; set; }

    public string Fio { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Role Role { get; set; } = null!;
}
