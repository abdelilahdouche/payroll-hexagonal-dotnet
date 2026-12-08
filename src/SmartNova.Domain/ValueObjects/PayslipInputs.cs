namespace SmartNova.Domain.ValueObjects;

/// <summary>What the payroll officer types for a payslip: absences, overtime, earnings, funds, advance, end-of-contract amounts.</summary>
/// <remarks><c>HoursWorked</c> is the hours paid to an employee of an hourly profile; it is ignored for the other profiles.</remarks>
public sealed record PayslipInputs(
    decimal UnpaidDays,
    decimal WorkedHolidays,
    decimal DaysWorked,
    decimal Advance,
    IReadOnlyList<OvertimeEntry> Overtime,
    IReadOnlyList<EarningEntry> Earnings,
    IReadOnlyList<FundEntry> Funds,
    TerminationEntry? Termination,
    decimal HoursWorked = 0m
)
{
    public static PayslipInputs Empty { get; } = new(0, 0, 0, 0, [], [], [], null);

    public void EnsureValid()
    {
        if (UnpaidDays < 0 || WorkedHolidays < 0 || DaysWorked < 0 || HoursWorked < 0 || Advance < 0)
            throw new DomainException("Days, hours and advance cannot be negative.");
        if (Overtime.Any(o => o.Hours < 0 || o.Rate < 0))
            throw new DomainException("Overtime hours and rates cannot be negative.");
        if (Earnings.Any(e => e.Amount < 0) || Funds.Any(f => f.EmployeeAmount < 0 || f.EmployerAmount < 0))
            throw new DomainException("Amounts cannot be negative.");
        if (
            Earnings.GroupBy(e => e.EarningId).Any(g => g.Count() > 1)
            || Funds.GroupBy(f => f.FundId).Any(g => g.Count() > 1)
        )
            throw new DomainException("An earning or a fund cannot be given twice on the same payslip.");
        if (Termination is { } t && (t.Notice < 0 || t.LeavePayout < 0 || t.Severance < 0 || t.Damages < 0))
            throw new DomainException("End-of-contract amounts cannot be negative.");
    }
}
