namespace SmartNova.Domain.Payroll;

/// <summary>One printed line of the payslip. Amounts are positive; the category says whether it is a gain, a deduction or an employer cost.</summary>
public sealed record PayrollLine(
    string Code,
    string Label,
    LineCategory Category,
    decimal Base,
    decimal Rate,
    decimal EmployeeAmount,
    decimal EmployerAmount,
    bool TaxableForIncomeTax = false,
    bool TaxableForCnss = false
);
