namespace SmartNova.Application.UseCases;

public sealed class ListEmployeesUseCase(IEmployeeRepository employees) : IListEmployeesUseCase
{
    public async Task<IReadOnlyList<EmployeeResponse>> ExecuteAsync(
        ListEmployeesRequest query,
        CancellationToken cancellationToken = default
    ) =>
        [.. (await employees.ListAsync(query.ActiveOnly, query.Search, cancellationToken)).Select(e => e.ToResponse())];
}
