using System.Text.Json;
using SmartNova.Application.Email;
using SmartNova.Infrastructure.Email.Contracts;

namespace SmartNova.Infrastructure.Email;

/// <summary>Single responsibility: Mailjet answer → <see cref="EmailSendResult"/> (the id Mailjet gave) or <see cref="EmailDeliveryException"/> (the first reason Mailjet gave).</summary>
public sealed class MailjetResponseParser : IMailjetResponseParser
{
    public async Task<EmailSendResult> ParseAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(response);
        var text = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        var parsed = Deserialize(text);

        var first = parsed?.Messages?.FirstOrDefault();
        if (response.IsSuccessStatusCode && first is { Status: "success" })
            return new EmailSendResult(first.To?.FirstOrDefault()?.MessageUuid);

        // Only the reason Mailjet gives: the body of the request (the employee's address, the amounts) is never repeated
        var reason = first?.Errors?.FirstOrDefault()?.ErrorMessage ?? parsed?.ErrorMessage ?? "no detail";
        throw new EmailDeliveryException($"Mailjet refused the message ({(int)response.StatusCode}): {reason}.");
    }

    private static MailjetSendResponse? Deserialize(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;
        try
        {
            return JsonSerializer.Deserialize<MailjetSendResponse>(text, MailjetJson.Options);
        }
        catch (JsonException)
        {
            // An answer that is not Mailjet's (a proxy page): the caller goes on with the status code alone
            return null;
        }
    }
}
