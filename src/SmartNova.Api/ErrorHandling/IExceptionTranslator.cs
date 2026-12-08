namespace SmartNova.Api.ErrorHandling;

/// <summary>Knows one kind of failure and what HTTP answer it deserves. Adding a kind of failure is adding a translator: nothing else changes.</summary>
public interface IExceptionTranslator
{
    /// <returns>The answer for this exception, or null when it is not a failure this translator knows.</returns>
    ProblemInfo? Translate(Exception exception);
}
