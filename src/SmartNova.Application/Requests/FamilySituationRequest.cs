namespace SmartNova.Application.Requests;

/// <summary>A family situation as the caller sends it (an empty id is a new one).</summary>
public sealed record FamilySituationRequest(
    Guid Id,
    DateTime EffectiveFrom,
    MaritalStatus MaritalStatus,
    int Children,
    int Dependants
);
