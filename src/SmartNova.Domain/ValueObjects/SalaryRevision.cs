namespace SmartNova.Domain.ValueObjects;

/// <summary>The base salary of an employee from a date on (a raise is a new revision, never an overwrite).</summary>
public sealed record SalaryRevision(Guid Id, DateTime EffectiveFrom, decimal BaseSalary, string? Reason);
