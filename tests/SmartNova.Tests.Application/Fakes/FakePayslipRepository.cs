namespace SmartNova.Tests.Application.Fakes;

internal sealed class FakePayslipRepository(params Payslip[] items) : IPayslipRepository
{
    public Task<Payslip?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(items.FirstOrDefault(p => p.Id == id));

    public Task<bool> ExistsAsync(
        Guid employeeId,
        Guid periodId,
        int fortnight,
        CancellationToken cancellationToken = default
    ) => Task.FromResult(false);

    public Task SaveAsync(Payslip payslip, CancellationToken cancellationToken = default) => Task.CompletedTask;
}
