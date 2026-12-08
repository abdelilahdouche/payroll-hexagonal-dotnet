namespace SmartNova.Tests.Infrastructure;

/// <summary>Test helper: sends back what a response says (the way a client edits a loaded employee).</summary>
internal static class ResponseExtensions
{
    public static SalaryRevisionRequest ToRequest(this SalaryRevisionResponse s) =>
        new(s.Id, s.EffectiveFrom, s.BaseSalary, s.Reason);
}
