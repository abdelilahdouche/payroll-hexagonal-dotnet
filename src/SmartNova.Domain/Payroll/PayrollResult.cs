namespace SmartNova.Domain.Payroll;

/// <summary>The outcome of a calculation: totals, printed lines and what was applied (for reproducibility).</summary>
public sealed record PayrollResult(
    decimal PaidDays,
    decimal BaseSalary,
    decimal OvertimeAmount,
    decimal SeniorityAmount,
    decimal EarningsAmount,
    decimal GrossSalary,
    decimal CnssBase,
    decimal CnssCeilinged,
    decimal CnssEmployee,
    decimal AmoEmployee,
    decimal TaxableGross,
    decimal ProfessionalExpenses,
    decimal NetTaxable,
    decimal IncomeTax,
    decimal Css,
    decimal FundsEmployee,
    decimal Advance,
    decimal NetBeforeRounding,
    decimal Rounding,
    decimal NetSalary,
    decimal EmployerContributions,
    decimal TotalDeductions,
    IReadOnlyList<PayrollLine> Lines,
    PayrollSnapshot Snapshot,
    // Gross the professional expenses are worked out on: the taxable gross without the benefits in kind (0: the taxable gross, payslips from before this figure was kept)
    decimal ExpenseBase = 0m
);
