namespace SmartNova.Application.Requests;

/// <summary>The employees of the company by number; <paramref name="Search"/> matches number, name, national id or CNSS number.</summary>
public sealed record ListEmployeesRequest(string? Search = null, bool ActiveOnly = false);
