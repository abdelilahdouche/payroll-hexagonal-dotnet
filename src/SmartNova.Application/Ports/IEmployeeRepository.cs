namespace SmartNova.Application.Ports;

/// <summary>Port: how the use cases read and write employees. The adapter (EF Core) lives in the Infrastructure.</summary>
public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Employees of the current company, by number. <paramref name="text"/> matches number, name, national id or CNSS number.</summary>
    Task<IReadOnlyList<Employee>> ListAsync(
        bool activeOnly,
        string? text,
        CancellationToken cancellationToken = default
    );

    Task<bool> NumberExistsAsync(string number, Guid? exceptId, CancellationToken cancellationToken = default);

    /// <summary>Inserts or updates the employee with its dated history; a stale <see cref="Employee.Etag"/> raises a concurrency exception.</summary>
    Task SaveAsync(Employee employee, CancellationToken cancellationToken = default);
}
