namespace SmartNova.Application.Requests;

/// <summary>A draft payslip of an employee for a period (fortnight 0 = monthly). One per employee, period and fortnight.</summary>
public sealed record CreatePayslipRequest(Guid EmployeeId, Guid PeriodId, int Fortnight = 0);
