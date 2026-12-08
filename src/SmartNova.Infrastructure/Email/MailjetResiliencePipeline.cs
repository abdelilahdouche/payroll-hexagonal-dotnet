using System.Net;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using Polly.Timeout;

namespace SmartNova.Infrastructure.Email;

/// <summary>
/// Resilience of the calls to Mailjet: total timeout, retry with exponential backoff and jitter, circuit breaker, timeout per attempt.
/// </summary>
/// <remarks>
/// A retry can send the same e-mail twice if Mailjet processed a request whose answer was lost. That is why an attempt
/// that times out is <b>not</b> retried (its outcome is unknown): only a refusal that proves nothing was sent
/// (429, 502, 503, 504) or a connection that could not be made is.
/// </remarks>
public static class MailjetResiliencePipeline
{
    private const int MaxRetryAfterSeconds = 30;

    public static void Configure(ResiliencePipelineBuilder<HttpResponseMessage> builder, MailjetOptions options)
    {
        builder.AddTimeout(TimeSpan.FromSeconds(options.TotalTimeoutSeconds));

        builder.AddRetry(
            new RetryStrategyOptions<HttpResponseMessage>
            {
                MaxRetryAttempts = options.MaxRetryAttempts,
                Delay = TimeSpan.FromMilliseconds(options.RetryDelayMilliseconds),
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = true,
                ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                    .Handle<HttpRequestException>()
                    .HandleResult(response => IsTransient(response.StatusCode)),
                DelayGenerator = args => new ValueTask<TimeSpan?>(RetryAfter(args.Outcome.Result)),
            }
        );

        builder.AddCircuitBreaker(
            new CircuitBreakerStrategyOptions<HttpResponseMessage>
            {
                FailureRatio = 0.5,
                MinimumThroughput = 5,
                SamplingDuration = TimeSpan.FromSeconds(30),
                BreakDuration = TimeSpan.FromSeconds(30),
                ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                    .Handle<HttpRequestException>()
                    .Handle<TimeoutRejectedException>()
                    .HandleResult(response =>
                        (int)response.StatusCode >= 500 || response.StatusCode == HttpStatusCode.TooManyRequests
                    ),
            }
        );

        builder.AddTimeout(TimeSpan.FromSeconds(options.TimeoutSeconds));
    }

    private static bool IsTransient(HttpStatusCode status) =>
        status
            is HttpStatusCode.TooManyRequests
                or HttpStatusCode.BadGateway
                or HttpStatusCode.ServiceUnavailable
                or HttpStatusCode.GatewayTimeout;

    // Mailjet tells how long to wait when it throttles: honour it (capped), otherwise the strategy's own backoff applies
    private static TimeSpan? RetryAfter(HttpResponseMessage? response) =>
        response?.Headers.RetryAfter?.Delta is { } delta && delta <= TimeSpan.FromSeconds(MaxRetryAfterSeconds)
            ? delta
            : null;
}
