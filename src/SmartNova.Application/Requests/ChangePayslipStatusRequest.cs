namespace SmartNova.Application.Requests;

/// <summary>Validate, bring back to calculated, mark as paid or undo the payment (the transitions are the domain's).</summary>
public sealed record ChangePayslipStatusRequest(Guid Id, PayslipAction Action, string? Etag = null);
