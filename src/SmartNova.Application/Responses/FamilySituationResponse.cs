namespace SmartNova.Application.Responses;

public sealed record FamilySituationResponse(
    Guid Id,
    DateTime EffectiveFrom,
    MaritalStatus MaritalStatus,
    int Children,
    int Dependants
);
