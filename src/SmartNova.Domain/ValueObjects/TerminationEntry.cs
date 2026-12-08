namespace SmartNova.Domain.ValueObjects;

/// <summary>End-of-contract amounts of a payslip (notice, leave payout, severance, damages).</summary>
public sealed record TerminationEntry(
    decimal Notice,
    decimal LeavePayout,
    decimal Severance,
    decimal Damages,
    decimal? ReferenceSalary = null
);
