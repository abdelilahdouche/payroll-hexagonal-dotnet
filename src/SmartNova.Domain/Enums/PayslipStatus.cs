namespace SmartNova.Domain.Enums;

/// <summary>Persisted as int: never renumber.</summary>
public enum PayslipStatus
{
    Draft = 0,
    Calculated = 1,
    Validated = 2,
    Paid = 3,
}
