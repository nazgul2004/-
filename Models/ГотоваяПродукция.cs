using System;
using System.Collections.Generic;

namespace Milk1.Models;

public partial class ГотоваяПродукция
{
    public int Id { get; set; }

    public string? Наименование { get; set; }

    public int? ЕдиницаИзмерения1 { get; set; }

    public double Количество { get; set; }

    public double Сумма { get; set; }

    public virtual ЕдиницыИзмерения? ЕдиницаИзмерения1Navigation { get; set; }

    public virtual ICollection<Ингредиенты> Ингредиентыs { get; set; } = new List<Ингредиенты>();

    public virtual ICollection<ПродажаПродукции> ПродажаПродукцииs { get; set; } = new List<ПродажаПродукции>();

    public virtual ICollection<ПроизводствоПродукции> ПроизводствоПродукцииs { get; set; } = new List<ПроизводствоПродукции>();
}
