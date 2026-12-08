namespace SmartNova.Domain.ValueObjects;

/// <summary>Marital status, children and dependants (for the income tax) of an employee from a date on.</summary>
public sealed record FamilySituation(
    Guid Id,
    DateTime EffectiveFrom,
    MaritalStatus MaritalStatus,
    int Children,
    int Dependants
);
