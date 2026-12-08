namespace SmartNova.Application.Responses;

public sealed record PayslipEmailResponse(Guid PayslipId, string SentTo, string? ProviderMessageId);
