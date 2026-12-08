namespace SmartNova.Application.Requests;

/// <summary>E-mails the net pay notice of a validated or paid payslip to the employee.</summary>
public sealed record SendPayslipByEmailRequest(Guid PayslipId);
