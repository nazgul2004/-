using System;
using System.Collections.Generic;

namespace Milk1.Models;

public partial class ЕдиницыИзмерения
{
    public int Id { get; set; }

    public string? Наименование { get; set; }

    public virtual ICollection<ГотоваяПродукция> ГотоваяПродукцияs { get; set; } = new List<ГотоваяПродукция>();

    public virtual ICollection<Сырьё> Сырьёs { get; set; } = new List<Сырьё>();
}
