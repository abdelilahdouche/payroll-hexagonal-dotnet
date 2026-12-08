namespace SmartNova.Application.Responses;

public sealed record SalaryRevisionResponse(Guid Id, DateTime EffectiveFrom, decimal BaseSalary, string? Reason);
