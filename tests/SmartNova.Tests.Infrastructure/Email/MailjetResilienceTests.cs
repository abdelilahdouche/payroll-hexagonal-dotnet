using System.Net;
using SmartNova.Infrastructure.Email;

namespace SmartNova.Tests.Infrastructure.Email;

/// <summary>
/// The resilience of the real registration (typed HttpClient + pipeline) with a network that fails the way Mailjet can:
/// what is retried, what is not, and when the circuit opens. The delays are shortened by configuration.
/// </summary>
public class MailjetResilienceTests
{
    private const string Success =
        """{"Messages":[{"Status":"success","To":[{"Email":"ali.alaoui@example.com","MessageUUID":"uuid-9"}]}]}""";

    private static readonly EmailMessage Message = new(
        "ali.alaoui@example.com",
        "Alaoui Ali",
        "Votre bulletin de paie BP-000001",
        "Bonjour Ali"
    );

    private static Task<HttpResponseMessage> Respond(HttpStatusCode status, string body = "{}") =>
        Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(body) });

    private static ServiceProvider Provider(SequenceHttpHandler handler, int timeoutSeconds = 15)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["Mailjet:ApiKey"] = "key",
                    ["Mailjet:SecretKey"] = "secret",
                    ["Mailjet:SenderEmail"] = "paie@example.com",
                    ["Mailjet:RetryDelayMilliseconds"] = "1",
                    ["Mailjet:TimeoutSeconds"] = timeoutSeconds.ToString(),
                }
            )
            .Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSmartNovaInfrastructure(configuration);
        services.AddHttpClient<IEmailSender, MailjetEmailSender>().ConfigurePrimaryHttpMessageHandler(() => handler);
        return services.BuildServiceProvider();
    }

    private static IEmailSender Sender(ServiceProvider provider) => provider.GetRequiredService<IEmailSender>();

    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.BadGateway)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    [InlineData(HttpStatusCode.GatewayTimeout)]
    public async Task A_transient_refusal_is_retried_until_it_goes_through(HttpStatusCode transient)
    {
        var handler = new SequenceHttpHandler(
            (attempt, _) => attempt < 3 ? Respond(transient) : Respond(HttpStatusCode.OK, Success)
        );
        using var provider = Provider(handler);

        var result = await Sender(provider).SendAsync(Message);

        Assert.Equal("uuid-9", result.ProviderMessageId);
        Assert.Equal(3, handler.Attempts);
    }

    [Fact]
    public async Task A_connection_failure_is_retried()
    {
        var handler = new SequenceHttpHandler(
            (attempt, _) =>
                attempt == 1 ? throw new HttpRequestException("connection reset") : Respond(HttpStatusCode.OK, Success)
        );
        using var provider = Provider(handler);

        await Sender(provider).SendAsync(Message);

        Assert.Equal(2, handler.Attempts);
    }

    [Fact]
    public async Task The_retries_stop_after_the_configured_number_and_the_failure_is_reported()
    {
        var handler = new SequenceHttpHandler((_, _) => Respond(HttpStatusCode.ServiceUnavailable));
        using var provider = Provider(handler);

        await Assert.ThrowsAsync<EmailDeliveryException>(() => Sender(provider).SendAsync(Message));

        // The first attempt and three retries
        Assert.Equal(4, handler.Attempts);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.InternalServerError)]
    public async Task A_refusal_that_a_retry_cannot_fix_or_that_may_have_been_processed_is_not_retried(
        HttpStatusCode status
    )
    {
        var handler = new SequenceHttpHandler((_, _) => Respond(status, """{"ErrorMessage":"refused"}"""));
        using var provider = Provider(handler);

        await Assert.ThrowsAsync<EmailDeliveryException>(() => Sender(provider).SendAsync(Message));

        Assert.Equal(1, handler.Attempts);
    }

    [Fact]
    public async Task An_attempt_that_times_out_is_not_retried_because_the_message_may_have_left()
    {
        var handler = new SequenceHttpHandler(
            async (_, token) =>
            {
                await Task.Delay(Timeout.Infinite, token);
                return new HttpResponseMessage(HttpStatusCode.OK);
            }
        );
        using var provider = Provider(handler, timeoutSeconds: 1);

        await Assert.ThrowsAsync<EmailDeliveryException>(() => Sender(provider).SendAsync(Message));

        Assert.Equal(1, handler.Attempts);
    }

    [Fact]
    public async Task After_repeated_failures_the_circuit_opens_and_no_call_reaches_the_network()
    {
        var handler = new SequenceHttpHandler((_, _) => Respond(HttpStatusCode.ServiceUnavailable));
        using var provider = Provider(handler);
        var sender = Sender(provider);

        // Two sends of four attempts each: enough failures for the breaker to open
        await Assert.ThrowsAsync<EmailDeliveryException>(() => sender.SendAsync(Message));
        await Assert.ThrowsAsync<EmailDeliveryException>(() => sender.SendAsync(Message));
        var attemptsBefore = handler.Attempts;

        var error = await Assert.ThrowsAsync<EmailDeliveryException>(() => sender.SendAsync(Message));

        Assert.Equal(attemptsBefore, handler.Attempts);
        Assert.Contains("temporarily unavailable", error.Message);
    }

    [Fact]
    public async Task The_caller_can_cancel_a_send_without_it_being_reported_as_a_delivery_failure()
    {
        var handler = new SequenceHttpHandler(
            async (_, token) =>
            {
                await Task.Delay(Timeout.Infinite, token);
                return new HttpResponseMessage(HttpStatusCode.OK);
            }
        );
        using var provider = Provider(handler);
        using var cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Sender(provider).SendAsync(Message, cancellation.Token)
        );
    }
}
