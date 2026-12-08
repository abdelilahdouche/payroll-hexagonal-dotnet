namespace SmartNova.Tests.Application.Fakes;

/// <summary>An <see cref="IEmployeeRepository"/> over a list kept in memory, written by hand: no mocking framework, the port is small enough.</summary>
internal sealed class FakeEmployeeRepository(params Employee[] items) : IEmployeeRepository
{
    public Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(items.FirstOrDefault(e => e.Id == id));

    public Task<IReadOnlyList<Employee>> ListAsync(
        bool activeOnly,
        string? text,
        CancellationToken cancellationToken = default
    ) => Task.FromResult<IReadOnlyList<Employee>>(items);

    public Task<bool> NumberExistsAsync(string number, Guid? exceptId, CancellationToken cancellationToken = default) =>
        Task.FromResult(false);

    public Task SaveAsync(Employee employee, CancellationToken cancellationToken = default) => Task.CompletedTask;
}
