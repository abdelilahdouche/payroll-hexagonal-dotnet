namespace SmartNova.Domain.Payroll;

/// <summary>Professional expenses (frais professionnels).</summary>
public sealed record ProfessionalExpenseRule(string Regime, decimal? UpToAnnualGross, decimal Rate, decimal AnnualCap)
{
    public const string DefaultRegime = "DEFAULT";
}
