using System;
using System.Collections.Generic;

namespace Milk1.Models;

public partial class Бюджет
{
    public int Id { get; set; }

    public double? СуммаБюджета { get; set; }

    public double? Процент { get; set; }

    public double Bonus { get; set; }
}
