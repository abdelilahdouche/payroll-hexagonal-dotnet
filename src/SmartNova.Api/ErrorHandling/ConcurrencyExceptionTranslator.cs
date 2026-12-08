using Microsoft.EntityFrameworkCore;

namespace SmartNova.Api.ErrorHandling;

/// <summary>Somebody else saved the same item first (stale rowversion): 409.</summary>
public sealed class ConcurrencyExceptionTranslator : IExceptionTranslator
{
    public ProblemInfo? Translate(Exception exception) =>
        exception is DbUpdateConcurrencyException
            ? new ProblemInfo(
                StatusCodes.Status409Conflict,
                "This item was modified in the meantime by another user: reload it and try again."
            )
            : null;
}
