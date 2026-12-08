namespace SmartNova.Infrastructure.Email.Contracts;

/// <summary>Shape of the Mailjet Send API v3.1 (request or answer).</summary>
internal sealed record MailjetResponseMessage(
    string? Status,
    IReadOnlyList<MailjetResponseRecipient>? To,
    IReadOnlyList<MailjetResponseError>? Errors
);
