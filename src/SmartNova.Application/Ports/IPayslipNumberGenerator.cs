namespace SmartNova.Application.Ports;

/// <summary>Port: gives the number of the next payslip of the company (« BP-000001 »). Kept apart from the repository, which stores and reads, and does not number.</summary>
public interface IPayslipNumberGenerator
{
    Task<string> NextAsync(CancellationToken cancellationToken = default);
}
