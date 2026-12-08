using System.Text.Json.Serialization;

namespace SmartNova.Infrastructure.Email.Contracts;

/// <summary>Shape of the Mailjet Send API v3.1 (request or answer).</summary>
internal sealed record MailjetResponseRecipient(
    string? Email,
    [property: JsonPropertyName("MessageUUID")] string? MessageUuid
);
