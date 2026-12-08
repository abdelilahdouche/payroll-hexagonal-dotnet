namespace SmartNova.Domain.Payroll;

/// <summary>How the law treats a kind of contract: which contributions apply, how income tax is withheld, seniority.</summary>
public sealed record ContractRule(
    ContractType Type,
    bool CnssApplicable,
    bool EmployerCnssApplicable,
    bool AmoApplicable,
    bool EmployerAmoApplicable,
    IncomeTaxMode IncomeTax,
    decimal FlatRate,
    bool SeniorityEligible
);
