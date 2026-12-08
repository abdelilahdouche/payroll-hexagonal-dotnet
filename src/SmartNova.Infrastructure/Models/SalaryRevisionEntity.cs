namespace SmartNova.Infrastructure.Models;

public sealed class SalaryRevisionEntity
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public decimal BaseSalary { get; set; }
    public string? Reason { get; set; }
}
