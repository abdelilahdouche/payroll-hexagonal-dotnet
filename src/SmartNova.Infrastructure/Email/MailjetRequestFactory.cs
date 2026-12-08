using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Microsoft.Extensions.Options;
using SmartNova.Application.Email;
using SmartNova.Infrastructure.Email.Contracts;

namespace SmartNova.Infrastructure.Email;

/// <summary>Single responsibility: <see cref="EmailMessage"/> → Mailjet request (<c>POST v3.1/send</c>, basic authentication with the API key and the secret key).</summary>
public sealed class MailjetRequestFactory(IOptions<MailjetOptions> options) : IMailjetRequestFactory
{
    private readonly MailjetOptions _options = options.Value;

    public HttpRequestMessage Create(EmailMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        if (!_options.IsConfigured)
            throw new EmailDeliveryException(
                "Mailjet is not configured (ApiKey, SecretKey and SenderEmail are required)."
            );

        var body = new MailjetSendRequest([
            new MailjetMessage(
                new MailjetAddress(_options.SenderEmail, _options.SenderName),
                [new MailjetAddress(message.ToAddress, message.ToName)],
                message.Subject,
                message.TextBody,
                message.Attachments is { Count: > 0 } attachments
                    ?
                    [
                        .. attachments.Select(a => new MailjetAttachment(
                            a.ContentType,
                            a.FileName,
                            Convert.ToBase64String(a.Content)
                        )),
                    ]
                    : null
            ),
        ]);

        var request = new HttpRequestMessage(HttpMethod.Post, "v3.1/send")
        {
            Content = JsonContent.Create(body, options: MailjetJson.Options),
        };
        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Basic",
            Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_options.ApiKey}:{_options.SecretKey}"))
        );
        return request;
    }
}
