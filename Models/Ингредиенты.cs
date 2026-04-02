using System;
using System.Collections.Generic;

namespace Milk1.Models;

public partial class Ингредиенты
{
    public int Id { get; set; }

    public int? Продукция { get; set; }

    public int? Сырье { get; set; }

    public double Количество { get; set; }

    public virtual ГотоваяПродукция? ПродукцияNavigation { get; set; }

    public virtual Сырьё? СырьеNavigation { get; set; }
}
