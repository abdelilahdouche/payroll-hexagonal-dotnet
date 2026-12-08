namespace SmartNova.Application.UseCases;

public sealed class ChangePayslipStatusUseCase(
    IPayslipRepository payslips,
    ICompanyScopeProvider companyScope,
    TimeProvider clock
) : IChangePayslipStatusUseCase
{
    public async Task<PayslipResponse> ExecuteAsync(
        ChangePayslipStatusRequest command,
        CancellationToken cancellationToken = default
    )
    {
        var payslip = await payslips.GetByIdAsync(command.Id, cancellationToken);
        if (payslip is null || payslip.CompanyId != companyScope.CurrentCompanyId)
            throw new DomainException("The payslip does not exist.");
        if (command.Etag is not null && command.Etag != payslip.Etag)
            throw new DomainException(
                "This payslip was modified in the meantime by another user: reload it and start again."
            );

        payslip.Apply(command.Action, clock.GetUtcNow().UtcDateTime, companyScope.CurrentUserId);
        await payslips.SaveAsync(payslip, cancellationToken);
        return (await payslips.GetByIdAsync(payslip.Id, cancellationToken) ?? payslip).ToResponse();
    }
}
