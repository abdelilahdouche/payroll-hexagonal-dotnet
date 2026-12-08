namespace SmartNova.Tests.Support;

/// <summary>Replaces the Mailjet adapter in the tests that go through the use cases or the API: remembers what would have been sent.</summary>
public sealed class FakeEmailSender : IEmailSender
{
    private readonly List<EmailMessage> _sent = [];

    public IReadOnlyList<EmailMessage> Sent
    {
        get
        {
            lock (_sent)
                return [.. _sent];
        }
    }

    public Exception? Failure { get; set; }

    public Task<EmailSendResult> SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        if (Failure is not null)
            throw Failure;
        lock (_sent)
            _sent.Add(message);
        return Task.FromResult(new EmailSendResult($"fake-{_sent.Count}"));
    }
}
