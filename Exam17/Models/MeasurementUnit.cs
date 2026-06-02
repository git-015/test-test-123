using System;
using System.Collections.Generic;

namespace Exam17.Models;

public partial class MeasurementUnit
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
