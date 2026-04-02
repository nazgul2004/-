using System;
using System.Collections.Generic;

namespace Milk1.Models;

public partial class Credit
{
    public long Id { get; set; }

    public decimal Amount { get; set; }

    public DateOnly StartDate { get; set; }

    public int Years { get; set; }

    public decimal AnnualRate { get; set; }

    public decimal PenaltyRate { get; set; }

    public virtual ICollection<Creditpayment> Creditpayments { get; set; } = new List<Creditpayment>();
}
