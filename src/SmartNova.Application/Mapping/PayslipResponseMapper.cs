namespace SmartNova.Application.Mapping;

public static class PayslipResponseMapper
{
    public static PayslipResponse ToResponse(this Payslip p) =>
        new(p.Id, p.Number, p.EmployeeId, p.PeriodId, p.Fortnight, p.Status, p.Result?.NetSalary, p.Etag);
}
