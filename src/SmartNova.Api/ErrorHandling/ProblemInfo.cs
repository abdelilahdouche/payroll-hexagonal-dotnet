namespace SmartNova.Api.ErrorHandling;

/// <summary>What the caller is told about a failure: the HTTP status and the reason.</summary>
public sealed record ProblemInfo(int StatusCode, string Detail);
