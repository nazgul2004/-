using System;
using System.Collections.Generic;

namespace Milk1.Models;

public partial class Должности
{
    public int Id { get; set; }

    public string? Должность { get; set; }

    public virtual ICollection<Сотрудники> Сотрудникиs { get; set; } = new List<Сотрудники>();
}
