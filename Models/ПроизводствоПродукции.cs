using System;
using System.Collections.Generic;

namespace Milk1.Models;

public partial class ПроизводствоПродукции
{
    public int Id { get; set; }

    public int? Продукция { get; set; }

    public double? Количество { get; set; }

    public DateOnly? Дата { get; set; }

    public int? Сотрудник { get; set; }

    public virtual ГотоваяПродукция? ПродукцияNavigation { get; set; }

    public virtual Сотрудники? СотрудникNavigation { get; set; }
}
