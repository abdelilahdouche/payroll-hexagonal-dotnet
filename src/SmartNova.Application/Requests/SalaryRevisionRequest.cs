namespace SmartNova.Application.Requests;

/// <summary>A salary revision as the caller sends it (an empty id is a new revision).</summary>
public sealed record SalaryRevisionRequest(Guid Id, DateTime EffectiveFrom, decimal BaseSalary, string? Reason);
