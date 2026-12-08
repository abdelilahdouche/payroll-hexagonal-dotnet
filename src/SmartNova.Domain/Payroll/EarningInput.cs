namespace SmartNova.Domain.Payroll;

/// <summary>An indemnity, bonus or benefit in kind of the payslip.</summary>
public sealed record EarningInput(
    Guid Id,
    string Code,
    string Label,
    EarningKind Kind,
    decimal Amount,
    decimal? PercentOfBase,
    bool Prorata,
    TaxRegime IncomeTax,
    decimal IncomeTaxExemptCap,
    TaxRegime Cnss,
    decimal CnssExemptCap,
    bool InSeniorityBase,
    bool InNetPay
);
