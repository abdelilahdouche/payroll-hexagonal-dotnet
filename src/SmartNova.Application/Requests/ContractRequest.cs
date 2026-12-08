namespace SmartNova.Application.Requests;

/// <summary>A contract of the employee as the caller sends it (an empty id is a new contract). Enums are shared with the domain on purpose: they are a closed vocabulary.</summary>
public sealed record ContractRequest(
    Guid Id,
    ContractType Type,
    DateTime StartDate,
    DateTime? EndDate,
    Guid ProfileId,
    PaymentFrequency Frequency,
    string? Regime,
    bool HourlyPay = false
);
