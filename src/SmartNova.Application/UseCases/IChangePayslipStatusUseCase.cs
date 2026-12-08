namespace SmartNova.Application.UseCases;

public interface IChangePayslipStatusUseCase
{
    Task<PayslipResponse> ExecuteAsync(
        ChangePayslipStatusRequest request,
        CancellationToken cancellationToken = default
    );
}
