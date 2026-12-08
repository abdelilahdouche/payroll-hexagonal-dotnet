namespace SmartNova.Infrastructure.Models;

public sealed class PayslipLineEntity
{
    public Guid Id { get; set; }
    public Guid PayslipId { get; set; }
    public int Order { get; set; }
    public string Code { get; set; } = null!;
    public string Label { get; set; } = null!;
    public int Category { get; set; }
    public decimal Base { get; set; }
    public decimal Rate { get; set; }
    public decimal EmployeeAmount { get; set; }
    public decimal EmployerAmount { get; set; }
    public bool TaxableForIncomeTax { get; set; }
    public bool TaxableForCnss { get; set; }
}
