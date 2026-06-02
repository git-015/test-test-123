using System;
using System.Collections.Generic;

namespace Exam17.Models;

public partial class RecivePoint
{
    public int Id { get; set; }

    public string? Address { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
