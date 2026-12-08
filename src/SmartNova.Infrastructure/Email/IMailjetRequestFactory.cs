using SmartNova.Application.Email;

namespace SmartNova.Infrastructure.Email;

/// <summary>Builds the HTTP request that Mailjet expects for a message.</summary>
public interface IMailjetRequestFactory
{
    /// <exception cref="EmailDeliveryException">Mailjet is not configured.</exception>
    HttpRequestMessage Create(EmailMessage message);
}
