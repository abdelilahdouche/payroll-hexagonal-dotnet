using Microsoft.Extensions.Logging;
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
        catch (TaskCanceledException exception) when (!cancellationToken.IsCancellationRequested)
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
