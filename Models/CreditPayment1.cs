using System;
using System.Collections.Generic;

namespace Milk1.Models;

public partial class CreditPayment1
{
    public int PaymentId { get; set; }

    public DateOnly? PaymentDate { get; set; }

    public decimal? PrincipalAmount { get; set; }

    public decimal? InterestRate { get; set; }

    public decimal? InterestAmount { get; set; }

    public decimal? TotalPayment { get; set; }

    public decimal? RemainingPrincipal { get; set; }

    public int? DaysLate { get; set; }

    public decimal? PenaltyAmount { get; set; }

    public decimal? FinalAmount { get; set; }
}
