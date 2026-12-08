namespace SmartNova.Application.UseCases;

public sealed class GetEmployeeUseCase(IEmployeeRepository employees) : IGetEmployeeUseCase
{
    public async Task<EmployeeResponse?> ExecuteAsync(
        GetEmployeeRequest query,
        CancellationToken cancellationToken = default
    ) => await employees.GetByIdAsync(query.Id, cancellationToken) is { } employee ? employee.ToResponse() : null;
}
