namespace SmartNova.Infrastructure.Email;

/// <summary>Section « Mailjet » of the configuration.</summary>
public sealed class MailjetOptions
{
    public const string Section = "Mailjet";

    public string BaseUrl { get; set; } = "https://api.mailjet.com/";
    public string ApiKey { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = "Service paie";
    public int TimeoutSeconds { get; set; } = 15;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(ApiKey)
        && !string.IsNullOrWhiteSpace(SecretKey)
        && !string.IsNullOrWhiteSpace(SenderEmail);
}
