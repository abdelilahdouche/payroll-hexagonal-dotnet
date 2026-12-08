namespace SmartNova.Application.Email;

/// <summary>An e-mail, whatever the provider that delivers it.</summary>
public sealed record EmailMessage(
    string ToAddress,
    string? ToName,
    string Subject,
    string TextBody,
    IReadOnlyList<EmailAttachment>? Attachments = null
);
