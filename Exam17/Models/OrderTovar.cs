using System;
using System.Collections.Generic;

namespace Exam17.Models;

public partial class OrderTovar
{
    public int Id { get; set; }

    public int? IdOrder { get; set; }

    public int? IdTovar { get; set; }

    public int? Amount { get; set; }

    public virtual Order? IdOrderNavigation { get; set; }

    public virtual Tovar? IdTovarNavigation { get; set; }
}
