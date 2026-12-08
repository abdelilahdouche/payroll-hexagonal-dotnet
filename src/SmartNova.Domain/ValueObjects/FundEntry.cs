namespace SmartNova.Domain.ValueObjects;

/// <summary>A fund attached to a payslip. The amounts are used only when the fund has no rate nor fixed amount of its own.</summary>
public sealed record FundEntry(Guid FundId, decimal EmployeeAmount, decimal EmployerAmount);
