namespace SmartNova.Infrastructure.Models;

public sealed class ContractEntity
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public int Type { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Guid ProfileId { get; set; }
    public int Frequency { get; set; }
    public string Regime { get; set; } = null!;
    public string? TerminationReason { get; set; }
    public bool HourlyPay { get; set; }
}
