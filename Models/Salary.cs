using System;
using System.Collections.Generic;

namespace Milk1.Models;

public partial class Salary
{
    public int Id { get; set; }

    public int IdSotr { get; set; }

    public int Year { get; set; }

    public byte Month { get; set; }

    public int QuaZakupkaSyrya { get; set; }

    public int QuaProizvodstvoProdukcii { get; set; }

    public int QuaProdajaProdukcii { get; set; }

    public int TotalQua { get; set; }

    public double Bonus { get; set; }

    public double TotalSalary { get; set; }

    public bool Status { get; set; }

    public double? General { get; set; }

    public virtual Сотрудники IdSotrNavigation { get; set; } = null!;
}
