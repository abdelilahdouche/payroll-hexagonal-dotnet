namespace SmartNova.Application.UseCases;

public interface IGetEmployeeUseCase
{
    Task<EmployeeResponse?> ExecuteAsync(GetEmployeeRequest request, CancellationToken cancellationToken = default);
}
