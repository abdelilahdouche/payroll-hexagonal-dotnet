namespace SmartNova.Application.Ports;

/// <summary>Port: how the use cases read and write payslips.</summary>
public interface IPayslipRepository
{
    Task<Payslip?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(
        Guid employeeId,
        Guid periodId,
        int fortnight,
        CancellationToken cancellationToken = default
    );
    Task SaveAsync(Payslip payslip, CancellationToken cancellationToken = default);
}
