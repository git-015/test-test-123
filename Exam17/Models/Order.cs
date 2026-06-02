using System;
using System.Collections.Generic;

namespace Exam17.Models;

public partial class Order
{
    public int Id { get; set; }

    public string? Articul { get; set; }

    public int? ClientId { get; set; }

    public int? StatusId { get; set; }

    public int? RecivePointId { get; set; }

    public DateOnly? DateOfOrder { get; set; }

    public DateOnly? DateOfDelivery { get; set; }

    public virtual Client? Client { get; set; }

    public virtual ICollection<OrderTovar> OrderTovars { get; set; } = new List<OrderTovar>();

    public virtual RecivePoint? RecivePoint { get; set; }

    public virtual OrderStatus? Status { get; set; }
}
