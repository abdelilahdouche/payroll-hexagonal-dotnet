using SmartNova.Application.Email;

namespace SmartNova.Api.ErrorHandling;

/// <summary>The e-mail provider is the one that failed and nothing was sent: 502, the caller can retry.</summary>
public sealed class EmailDeliveryExceptionTranslator : IExceptionTranslator
{
    public ProblemInfo? Translate(Exception exception) =>
        exception is EmailDeliveryException
            ? new ProblemInfo(StatusCodes.Status502BadGateway, exception.Message)
            : null;
}
