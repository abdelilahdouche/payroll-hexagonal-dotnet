using SmartNova.Application.Ports;

namespace SmartNova.Api.Middleware;

/// <summary>Tells the repositories which company ("dossier") the request works on, from the <c>X-Company-Id</c> header.</summary>
public sealed class CompanyScopeMiddleware(RequestDelegate next)
{
    public const string HeaderName = "X-Company-Id";

    public async Task InvokeAsync(HttpContext http, ICompanyScopeSelector selector)
    {
        if (!http.Request.Path.StartsWithSegments("/api"))
        {
            await next(http);
            return;
        }

        if (!Guid.TryParse(http.Request.Headers[HeaderName].ToString(), out var companyId) || companyId == Guid.Empty)
        {
            await Results
                .Problem(detail: $"The {HeaderName} header is required.", statusCode: StatusCodes.Status400BadRequest)
                .ExecuteAsync(http);
            return;
        }

        selector.Select(companyId);
        await next(http);
    }
}
