namespace SmartNova.Domain.ValueObjects;

/// <summary>Overtime hours typed on a payslip, at a surcharge in % (25, 50, 100).</summary>
public sealed record OvertimeEntry(decimal Rate, decimal Hours);
