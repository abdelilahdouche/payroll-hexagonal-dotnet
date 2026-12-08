using System.Net;
using System.Text;
using SmartNova.Infrastructure.Email;

namespace SmartNova.Tests.Infrastructure.Email;

/// <summary>What Mailjet answered, turned into the result of the port or into the failure.</summary>
public class MailjetResponseParserTests
{
    private readonly MailjetResponseParser _parser = new();

    private static HttpResponseMessage Json(HttpStatusCode status, string json) =>
        new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    private const string Success =
        """{"Messages":[{"Status":"success","To":[{"Email":"ali.alaoui@example.com","MessageUUID":"uuid-123","MessageID":1,"MessageHref":"https://api.mailjet.com/v3/REST/message/1"}]}]}""";

    [Fact]
    public async Task The_id_given_by_mailjet_is_returned_to_trace_the_delivery()
    {
        var result = await _parser.ParseAsync(Json(HttpStatusCode.OK, Success));

        Assert.Equal("uuid-123", result.ProviderMessageId);
    }

    [Fact]
    public async Task A_refusal_gives_the_reason_of_mailjet_and_never_the_content_of_the_message()
    {
        const string refused =
            """{"Messages":[{"Status":"error","Errors":[{"ErrorIdentifier":"x","ErrorCode":"mj-0013","StatusCode":400,"ErrorMessage":"\"ali.alaoui@example.com\" is an invalid email address."}]}]}""";

        var error = await Assert.ThrowsAsync<EmailDeliveryException>(() =>
            _parser.ParseAsync(Json(HttpStatusCode.BadRequest, refused))
        );

        Assert.Contains("400", error.Message);
        Assert.Contains("invalid email address", error.Message);
        Assert.DoesNotContain("Bonjour Ali", error.Message);
    }

    [Fact]
    public async Task Bad_credentials_are_a_delivery_failure_not_a_crash()
    {
        var error = await Assert.ThrowsAsync<EmailDeliveryException>(() =>
            _parser.ParseAsync(
                Json(
                    HttpStatusCode.Unauthorized,
                    """{"ErrorIdentifier":"i","ErrorCode":"mj-0003","StatusCode":401,"ErrorMessage":"API key authentication/authorization failure."}"""
                )
            )
        );

        Assert.Contains("401", error.Message);
        Assert.Contains("authentication/authorization failure", error.Message);
    }

    [Fact]
    public async Task An_answer_that_is_not_json_is_still_a_delivery_failure_with_its_status()
    {
        using var response = new HttpResponseMessage(HttpStatusCode.BadGateway)
        {
            Content = new StringContent("<html>Bad gateway</html>"),
        };

        var error = await Assert.ThrowsAsync<EmailDeliveryException>(() => _parser.ParseAsync(response));

        Assert.Contains("502", error.Message);
    }

    [Fact]
    public async Task A_success_status_without_the_success_body_is_not_taken_for_a_delivery()
    {
        var error = await Assert.ThrowsAsync<EmailDeliveryException>(() =>
            _parser.ParseAsync(Json(HttpStatusCode.OK, "{}"))
        );

        Assert.Contains("200", error.Message);
    }
}
