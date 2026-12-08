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

    /// <summary>Limit of one attempt.</summary>
    public int TimeoutSeconds { get; set; } = 15;

    /// <summary>Limit of the whole exchange, retries included.</summary>
    public int TotalTimeoutSeconds { get; set; } = 60;

    /// <summary>Retries after the first attempt (0 = none).</summary>
    public int MaxRetryAttempts { get; set; } = 3;

    /// <summary>Delay before the first retry; it doubles at each following one.</summary>
    public int RetryDelayMilliseconds { get; set; } = 500;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(ApiKey)
        && !string.IsNullOrWhiteSpace(SecretKey)
        && !string.IsNullOrWhiteSpace(SenderEmail);
}
