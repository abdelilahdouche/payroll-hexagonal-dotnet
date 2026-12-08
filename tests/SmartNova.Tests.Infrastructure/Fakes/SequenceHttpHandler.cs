namespace SmartNova.Tests.Infrastructure.Fakes;

/// <summary>Stands in for the network and counts the attempts: the answer may depend on the number of the attempt.</summary>
internal sealed class SequenceHttpHandler(Func<int, CancellationToken, Task<HttpResponseMessage>> answer)
    : HttpMessageHandler
{
    private int _attempts;

    public int Attempts => _attempts;

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    ) => answer(Interlocked.Increment(ref _attempts), cancellationToken);
}
