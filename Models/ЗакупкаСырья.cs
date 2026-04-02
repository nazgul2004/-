using System;
using System.Collections.Generic;

namespace Milk1.Models;

public partial class ЗакупкаСырья
{
    public int Id { get; set; }

    public int? Сырье { get; set; }

    public double? Количество { get; set; }

    public double? Сумма { get; set; }

    public DateOnly? Дата { get; set; }

    public int? Сотрудник { get; set; }

    public virtual Сотрудники? СотрудникNavigation { get; set; }

    public virtual Сырьё? СырьеNavigation { get; set; }
}
