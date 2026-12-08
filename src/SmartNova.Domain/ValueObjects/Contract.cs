namespace SmartNova.Domain.ValueObjects;

/// <summary>A contract of an employee.</summary>
public sealed record Contract(
    Guid Id,
    ContractType Type,
    DateTime StartDate,
    DateTime? EndDate,
    Guid ProfileId,
    PaymentFrequency Frequency,
    string Regime,
    string? TerminationReason,
    bool HourlyPay = false
)
{
    public bool CoversDay(DateTime day) =>
        day.Date >= StartDate.Date && (EndDate is null || day.Date <= EndDate.Value.Date);
}
