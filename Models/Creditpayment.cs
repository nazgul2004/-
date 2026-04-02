using System;
using System.Collections.Generic;

namespace Milk1.Models;

public partial class Creditpayment
{
    public long Id { get; set; }

    public DateOnly PaymentDate { get; set; }

    public decimal PrincipalPart { get; set; }

    public decimal InterestPart { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal RemainingPrincipal { get; set; }

    public int DaysOverdue { get; set; }

    public decimal PenaltyAmount { get; set; }

    public decimal FinalAmount { get; set; }

    public long CreditId { get; set; }

    public virtual Credit Credit { get; set; } = null!;
}
