using SmartNova.Domain.Enums;

namespace SmartNova.Api.Requests;

/// <summary>The body of <c>POST /payslips/{id}/status</c>: the id is in the route, so it is not repeated here. The endpoint builds the application request from both.</summary>
public sealed record ChangePayslipStatusHttpRequest(PayslipAction Action, string? Etag);
