using SmartNova.Application.Email;

namespace SmartNova.Infrastructure.Email;

/// <summary>Turns what Mailjet answered into the result of the port, or into the failure.</summary>
public interface IMailjetResponseParser
{
    /// <exception cref="EmailDeliveryException">Mailjet refused the message.</exception>
    Task<EmailSendResult> ParseAsync(HttpResponseMessage response, CancellationToken cancellationToken = default);
}
