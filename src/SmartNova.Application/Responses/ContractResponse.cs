namespace SmartNova.Application.Responses;

public sealed record ContractResponse(
    Guid Id,
    ContractType Type,
    DateTime StartDate,
    DateTime? EndDate,
    Guid ProfileId,
    PaymentFrequency Frequency,
    string Regime,
    bool HourlyPay
);
