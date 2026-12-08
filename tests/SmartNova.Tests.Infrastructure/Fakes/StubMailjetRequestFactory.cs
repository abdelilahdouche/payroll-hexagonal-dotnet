using SmartNova.Infrastructure.Email;

namespace SmartNova.Tests.Infrastructure.Fakes;

/// <summary>A factory that gives a request to nowhere, or refuses like an unconfigured one: the sender is tested without the Mailjet format.</summary>
internal sealed class StubMailjetRequestFactory(Exception? failure = null) : IMailjetRequestFactory
{
    public HttpRequestMessage Create(EmailMessage message) =>
        failure is null ? new HttpRequestMessage(HttpMethod.Post, "https://mailjet.test/v3.1/send") : throw failure;
}
