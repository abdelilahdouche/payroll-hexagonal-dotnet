namespace SmartNova.Application.Responses;

public sealed record PayslipResponse(
    Guid Id,
    string Number,
    Guid EmployeeId,
    Guid PeriodId,
    int Fortnight,
    PayslipStatus Status,
    decimal? NetSalary,
    string? Etag
);
