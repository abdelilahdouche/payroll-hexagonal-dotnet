using SmartNova.Infrastructure.Email;

namespace SmartNova.Tests.Infrastructure.Fakes;

internal sealed class StubMailjetResponseParser(EmailSendResult result) : IMailjetResponseParser
{
    public Task<EmailSendResult> ParseAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken = default
    ) => Task.FromResult(result);
}
