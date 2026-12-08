namespace SmartNova.Infrastructure.Email.Contracts;

/// <summary>Shape of the Mailjet Send API v3.1 (request or answer).</summary>
internal sealed record MailjetMessage(
    MailjetAddress From,
    IReadOnlyList<MailjetAddress> To,
    string Subject,
    string TextPart,
    IReadOnlyList<MailjetAttachment>? Attachments
);
