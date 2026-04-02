using Milk1.Models;

public class ProductionViewModel
{
    public int ProductId { get; set; }
    public int EmployeeId { get; set; }
    public double QuantityToProduce { get; set; }
    public DateOnly? ProductionDate { get; set; }
    public List<ГотоваяПродукция> Products { get; set; } = new();
    public List<Сотрудники> Employees { get; set; } = new();

    public string? SuccessMessage { get; set; }
}
