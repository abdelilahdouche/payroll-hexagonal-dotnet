namespace SmartNova.Application.UseCases;

public interface IListEmployeesUseCase
{
    Task<IReadOnlyList<EmployeeResponse>> ExecuteAsync(
        ListEmployeesRequest request,
        CancellationToken cancellationToken = default
    );
}
