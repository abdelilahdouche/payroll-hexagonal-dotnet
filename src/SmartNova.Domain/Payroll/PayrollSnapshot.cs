namespace SmartNova.Domain.Payroll;

/// <summary>What was applied to reach the result: kept with the payslip so that it can be explained and recalculated later.</summary>
public sealed record PayrollSnapshot(
    decimal ProfessionalExpenseRate,
    decimal IncomeTaxRate,
    decimal IncomeTaxDeduction,
    decimal FamilyDeduction,
    decimal SeniorityRate,
    decimal SeniorityYears,
    decimal HourlyRate,
    decimal AnnualizedNetTaxable
);
