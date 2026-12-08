namespace SmartNova.Application.UseCases;

public interface ICreatePayslipUseCase
{
    Task<PayslipResponse> ExecuteAsync(CreatePayslipRequest request, CancellationToken cancellationToken = default);
}
