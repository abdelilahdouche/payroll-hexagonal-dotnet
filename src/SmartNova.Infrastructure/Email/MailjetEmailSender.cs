using Microsoft.Extensions.Logging;
using Polly.CircuitBreaker;
using Polly.Timeout;
using SmartNova.Application.Email;
using SmartNova.Application.Ports;

namespace SmartNova.Infrastructure.Email;

/// <summary>Adapter of <see cref="IEmailSender"/> on Mailjet.</summary>
public sealed class MailjetEmailSender(
    HttpClient http,
    IMailjetRequestFactory requests,
    IMailjetResponseParser responses,
    ILogger<MailjetEmailSender> logger
) : IEmailSender
{
    public async Task<EmailSendResult> SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        using var request = requests.Create(message);

        HttpResponseMessage response;
        try
        {
            response = await http.SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
        catch (HttpRequestException exception)
        {
            // Never the subject, the body or the address: a log line must not hold what the e-mail says
            logger.LogWarning(exception, "Mailjet could not be reached.");
            throw new EmailDeliveryException("Mailjet could not be reached.", exception);
        }
        catch (BrokenCircuitException exception)
        {
            logger.LogWarning(exception, "Mailjet calls are suspended after repeated failures.");
            throw new EmailDeliveryException("Mailjet is temporarily unavailable.", exception);
        }
        catch (Exception exception)
            when (exception is TimeoutRejectedException
                || (exception is TaskCanceledException && !cancellationToken.IsCancellationRequested)
            )
        {
            logger.LogWarning(exception, "Mailjet did not answer in time.");
            throw new EmailDeliveryException("Mailjet did not answer in time.", exception);
        }

        using (response)
        {
            try
            {
                return await responses.ParseAsync(response, cancellationToken).ConfigureAwait(false);
            }
            catch (EmailDeliveryException)
            {
                logger.LogWarning("Mailjet refused the message (HTTP {StatusCode}).", (int)response.StatusCode);
                throw;
            }
        }
    }
}
