using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using SmartNova.Infrastructure.Email;

namespace SmartNova.Tests.Infrastructure.Email;

/// <summary>The contract with Mailjet, on the way out: URL, authentication, body. No network.</summary>
public class MailjetRequestFactoryTests
{
    private static readonly EmailMessage Message = new(
        "ali.alaoui@example.com",
        "Alaoui Ali",
        "Votre bulletin de paie BP-000001",
        "Bonjour Ali"
    );

    private static MailjetOptions Configured() =>
        new()
        {
            ApiKey = "key",
            SecretKey = "secret",
            SenderEmail = "paie@example.com",
            SenderName = "Service paie",
        };

    private static MailjetRequestFactory Factory(MailjetOptions? options = null) =>
        new(Options.Create(options ?? Configured()));

    private static async Task<JsonElement> BodyAsync(HttpRequestMessage request) =>
        JsonDocument.Parse(await request.Content!.ReadAsStringAsync()).RootElement.GetProperty("Messages")[0].Clone();

    [Fact]
    public void The_message_is_posted_to_the_send_api_v3_1_with_basic_authentication()
    {
        using var request = Factory().Create(Message);

        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal("v3.1/send", request.RequestUri!.ToString());
        Assert.Equal("Basic", request.Headers.Authorization!.Scheme);
        Assert.Equal(
            "key:secret",
            Encoding.UTF8.GetString(Convert.FromBase64String(request.Headers.Authorization.Parameter!))
        );
    }

    [Fact]
    public async Task The_body_follows_the_mailjet_format()
    {
        using var request = Factory()
            .Create(
                Message with
                {
                    Attachments = [new EmailAttachment("BP-000001.pdf", "application/pdf", [1, 2, 3])],
                }
            );

        var message = await BodyAsync(request);

        Assert.Equal("paie@example.com", message.GetProperty("From").GetProperty("Email").GetString());
        Assert.Equal("Service paie", message.GetProperty("From").GetProperty("Name").GetString());
        Assert.Equal("ali.alaoui@example.com", message.GetProperty("To")[0].GetProperty("Email").GetString());
        Assert.Equal("Alaoui Ali", message.GetProperty("To")[0].GetProperty("Name").GetString());
        Assert.Equal("Votre bulletin de paie BP-000001", message.GetProperty("Subject").GetString());
        Assert.Equal("Bonjour Ali", message.GetProperty("TextPart").GetString());
        var attachment = message.GetProperty("Attachments")[0];
        Assert.Equal(
            ("application/pdf", "BP-000001.pdf", Convert.ToBase64String([1, 2, 3])),
            (
                attachment.GetProperty("ContentType").GetString(),
                attachment.GetProperty("Filename").GetString(),
                attachment.GetProperty("Base64Content").GetString()
            )
        );
    }

    [Fact]
    public async Task Without_attachment_the_property_is_not_sent_at_all()
    {
        using var request = Factory().Create(Message);

        Assert.False((await BodyAsync(request)).TryGetProperty("Attachments", out _));
    }

    [Theory]
    [InlineData("", "secret", "paie@example.com")]
    [InlineData("key", "", "paie@example.com")]
    [InlineData("key", "secret", "")]
    public void Without_the_keys_or_the_sender_no_request_is_made(string apiKey, string secret, string sender)
    {
        var options = Configured();
        options.ApiKey = apiKey;
        options.SecretKey = secret;
        options.SenderEmail = sender;

        var error = Assert.Throws<EmailDeliveryException>(() => Factory(options).Create(Message));

        Assert.Contains("not configured", error.Message);
    }
}
