namespace SmartNova.Domain.ValueObjects;

/// <summary>An earning of the catalogue given to an employee on a payslip, with its amount (ignored when the earning is a % of the base).</summary>
public sealed record EarningEntry(Guid EarningId, decimal Amount);
