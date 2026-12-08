using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using SmartNova.Infrastructure.Email;

namespace SmartNova.Tests.Infrastructure.Email;

/// <summary>The adapter's own job.</summary>
public class MailjetEmailSenderTests
{
    private static readonly EmailMessage Message = new(
        "ali.alaoui@example.com",
        "Alaoui Ali",
        "Votre bulletin de paie BP-000001",
        "Bonjour Ali"
    );

    private static HttpResponseMessage Ok() => new(HttpStatusCode.OK);

    private static MailjetEmailSender Sender(
        StubHttpMessageHandler handler,
        IMailjetRequestFactory? requests = null,
        IMailjetResponseParser? responses = null,
        ILogger<MailjetEmailSender>? logger = null
    ) =>
        new(
            new HttpClient(handler),
            requests ?? new StubMailjetRequestFactory(),
            responses ?? new StubMailjetResponseParser(new EmailSendResult("uuid-1")),
            logger ?? NullLogger<MailjetEmailSender>.Instance
        );

    [Fact]
    public async Task It_sends_what_the_factory_built_and_returns_what_the_parser_read()
    {
        var handler = new StubHttpMessageHandler(_ => Ok());

        var result = await Sender(handler).SendAsync(Message);

        Assert.Equal("https://mailjet.test/v3.1/send", handler.Request!.RequestUri!.ToString());
        Assert.Equal("uuid-1", result.ProviderMessageId);
    }

    [Fact]
    public async Task A_factory_that_refuses_stops_the_exchange_before_the_network()
    {
        var handler = new StubHttpMessageHandler(_ => Ok());
        var sender = Sender(
            handler,
            new StubMailjetRequestFactory(new EmailDeliveryException("Mailjet is not configured."))
        );

        await Assert.ThrowsAsync<EmailDeliveryException>(() => sender.SendAsync(Message));

        Assert.Null(handler.Request);
    }

    [Fact]
    public async Task A_network_failure_is_a_delivery_failure()
    {
        var error = await Assert.ThrowsAsync<EmailDeliveryException>(() =>
            Sender(new StubHttpMessageHandler(_ => throw new HttpRequestException("connection refused")))
                .SendAsync(Message)
        );

        Assert.Contains("could not be reached", error.Message);
        Assert.IsType<HttpRequestException>(error.InnerException);
    }

    [Fact]
    public async Task A_timeout_is_a_delivery_failure()
    {
        var error = await Assert.ThrowsAsync<EmailDeliveryException>(() =>
            Sender(new StubHttpMessageHandler(_ => throw new TaskCanceledException("timeout"))).SendAsync(Message)
        );

        Assert.Contains("did not answer in time", error.Message);
    }

    [Fact]
    public async Task A_cancellation_requested_by_the_caller_is_not_hidden_as_a_delivery_failure()
    {
        using var cancel = new CancellationTokenSource();
        await cancel.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Sender(new StubHttpMessageHandler(_ => Ok())).SendAsync(Message, cancel.Token)
        );
    }

    [Fact]
    public async Task With_the_real_collaborators_a_success_answer_of_mailjet_gives_its_message_id()
    {
        var handler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                """{"Messages":[{"Status":"success","To":[{"Email":"ali.alaoui@example.com","MessageUUID":"uuid-123"}]}]}"""
            ),
        });
        var options = Options.Create(
            new MailjetOptions
            {
                ApiKey = "key",
                SecretKey = "secret",
                SenderEmail = "paie@example.com",
            }
        );
        var sender = new MailjetEmailSender(
            new HttpClient(handler) { BaseAddress = new Uri("https://api.mailjet.com/") },
            new MailjetRequestFactory(options),
            new MailjetResponseParser(),
            NullLogger<MailjetEmailSender>.Instance
        );

        var result = await sender.SendAsync(Message);

        Assert.Equal("https://api.mailjet.com/v3.1/send", handler.Request!.RequestUri!.ToString());
        Assert.Equal("uuid-123", result.ProviderMessageId);
    }

    [Fact]
    public void The_adapter_is_the_implementation_of_the_port_in_the_container()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["Mailjet:ApiKey"] = "key",
                    ["Mailjet:SecretKey"] = "secret",
                    ["Mailjet:SenderEmail"] = "paie@example.com",
                    ["Mailjet:TimeoutSeconds"] = "5",
                }
            )
            .Build();
        var services = new ServiceCollection();
        services.AddSmartNovaInfrastructure(configuration);

        using var provider = services.BuildServiceProvider();

        Assert.IsType<MailjetEmailSender>(provider.GetRequiredService<IEmailSender>());
        Assert.Equal(5, provider.GetRequiredService<IOptions<MailjetOptions>>().Value.TimeoutSeconds);
    }

    [Fact]
    public async Task A_failure_is_logged_without_the_content_of_the_message()
    {
        var logger = new CapturingLogger<MailjetEmailSender>();
        var handler = new StubHttpMessageHandler(_ => throw new HttpRequestException("connection refused"));

        await Assert.ThrowsAsync<EmailDeliveryException>(() => Sender(handler, logger: logger).SendAsync(Message));

        var entry = Assert.Single(logger.Entries);
        Assert.Equal(LogLevel.Warning, entry.Level);
        Assert.DoesNotContain("ali.alaoui@example.com", entry.Text);
        Assert.DoesNotContain("BP-000001", entry.Text);
    }
}
