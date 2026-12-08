using SmartNova.Api.ErrorHandling;

namespace SmartNova.Api.Middleware;

/// <summary>Gives a failure the HTTP answer its translator chose, so that no endpoint has its own try/catch.</summary>
public sealed class ExceptionTranslationMiddleware(
    RequestDelegate next,
    IEnumerable<IExceptionTranslator> translators,
    ILogger<ExceptionTranslationMiddleware> logger
)
{
    private readonly IReadOnlyList<IExceptionTranslator> _translators = [.. translators];

    public async Task InvokeAsync(HttpContext http)
    {
        try
        {
            await next(http);
        }
        catch (Exception exception) when (Translate(exception) is not null)
        {
            var problem = Translate(exception)!;
            // A client error (4xx) is the caller's business; a server-side failure (5xx) must leave a trace with its cause
            if (problem.StatusCode >= 500)
                logger.LogError(exception, "Request failed with HTTP {StatusCode}.", problem.StatusCode);
            await Results.Problem(detail: problem.Detail, statusCode: problem.StatusCode).ExecuteAsync(http);
        }
    }

    // Translators are asked in the order they were registered: the most specific first
    private ProblemInfo? Translate(Exception exception) =>
        _translators.Select(t => t.Translate(exception)).FirstOrDefault(p => p is not null);
}
