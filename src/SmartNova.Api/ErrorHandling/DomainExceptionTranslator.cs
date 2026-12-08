using SmartNova.Domain.Exceptions;

namespace SmartNova.Api.ErrorHandling;

/// <summary>A business rule refused the request: 400, with the message of the rule.</summary>
public sealed class DomainExceptionTranslator : IExceptionTranslator
{
    public ProblemInfo? Translate(Exception exception) =>
        exception is DomainException ? new ProblemInfo(StatusCodes.Status400BadRequest, exception.Message) : null;
}
