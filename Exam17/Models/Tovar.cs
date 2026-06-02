using System;
using System.Collections.Generic;

namespace Exam17.Models;

public partial class Tovar
{
    public int Id { get; set; }

    public string? Articul { get; set; }

    public string? Name { get; set; }

    public int? CategoryId { get; set; }

    public string? Description { get; set; }

    public int? ManufactuerId { get; set; }

    public int? DestrebioterId { get; set; }

    public decimal? Price { get; set; }

    public decimal? Discount { get; set; }

    public int? Amount { get; set; }

    public int? MeasurmentUnitId { get; set; }

    public byte[]? NameOfPhoto { get; set; }

    public string? Tovarcol { get; set; }

    public virtual Category? Category { get; set; }

    public virtual Destrebioter? Destrebioter { get; set; }

    public virtual Manufactuer? Manufactuer { get; set; }

    public virtual MeasurementUnit? MeasurmentUnit { get; set; }

    public virtual ICollection<OrderTovar> OrderTovars { get; set; } = new List<OrderTovar>();
}
