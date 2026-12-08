namespace SmartNova.Application.Email;

/// <summary>What the provider answered: the id it gave to the message, so that a delivery can be traced.</summary>
public sealed record EmailSendResult(string? ProviderMessageId);
