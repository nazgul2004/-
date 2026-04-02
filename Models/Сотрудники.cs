using System;
using System.Collections.Generic;

namespace Milk1.Models;

public partial class Сотрудники
{
    public int Id { get; set; }

    public string? Фио { get; set; }

    public int? Должность { get; set; }

    public string? Оклад { get; set; }

    public string? Адрес { get; set; }

    public string? Телефон { get; set; }

    public virtual ICollection<Salary> Salaries { get; set; } = new List<Salary>();

    public virtual Должности? ДолжностьNavigation { get; set; }

    public virtual ICollection<ЗакупкаСырья> ЗакупкаСырьяs { get; set; } = new List<ЗакупкаСырья>();

    public virtual ICollection<ПродажаПродукции> ПродажаПродукцииs { get; set; } = new List<ПродажаПродукции>();

    public virtual ICollection<ПроизводствоПродукции> ПроизводствоПродукцииs { get; set; } = new List<ПроизводствоПродукции>();
}
