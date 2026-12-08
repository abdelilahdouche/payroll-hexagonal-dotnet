namespace SmartNova.Application.UseCases;

public interface ISaveEmployeeUseCase
{
    Task<EmployeeResponse> ExecuteAsync(SaveEmployeeRequest request, CancellationToken cancellationToken = default);
}
