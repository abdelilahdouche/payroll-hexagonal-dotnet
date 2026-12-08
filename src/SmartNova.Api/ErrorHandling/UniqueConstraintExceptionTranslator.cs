using Microsoft.EntityFrameworkCore;

namespace SmartNova.Api.ErrorHandling;

/// <summary>A unique index refused the save (for example two payslips numbered at the same instant): 409, the caller can try again.</summary>
public sealed class UniqueConstraintExceptionTranslator : IExceptionTranslator
{
    public ProblemInfo? Translate(Exception exception) =>
        exception is DbUpdateException and not DbUpdateConcurrencyException
            ? new ProblemInfo(StatusCodes.Status409Conflict, "This item conflicts with an existing one: try again.")
            : null;
}
