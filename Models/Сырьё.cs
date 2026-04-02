using System;
using System.Collections.Generic;

namespace Milk1.Models;

public partial class Сырьё
{
    public int Id { get; set; }

    public string? Наименование { get; set; }

    public int? ЕдиницаИзмерения { get; set; }

    public double Количество { get; set; }

    public double Сумма { get; set; }

    public virtual ЕдиницыИзмерения? ЕдиницаИзмеренияNavigation { get; set; }

    public virtual ICollection<ЗакупкаСырья> ЗакупкаСырьяs { get; set; } = new List<ЗакупкаСырья>();

    public virtual ICollection<Ингредиенты> Ингредиентыs { get; set; } = new List<Ингредиенты>();
}
