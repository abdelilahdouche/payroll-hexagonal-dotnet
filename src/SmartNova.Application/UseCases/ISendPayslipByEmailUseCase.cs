namespace SmartNova.Application.UseCases;

public interface ISendPayslipByEmailUseCase
{
    Task<PayslipEmailResponse> ExecuteAsync(
        SendPayslipByEmailRequest request,
        CancellationToken cancellationToken = default
    );
}
