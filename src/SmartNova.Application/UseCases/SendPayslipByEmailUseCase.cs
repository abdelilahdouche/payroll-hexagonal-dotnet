namespace SmartNova.Application.UseCases;

/// <summary>Depends on ports only.</summary>
public sealed class SendPayslipByEmailUseCase(
    IPayslipRepository payslips,
    IEmployeeRepository employees,
    IPayslipEmailComposer composer,
    IEmailSender email,
    ICompanyScopeProvider companyScope
) : ISendPayslipByEmailUseCase
{
    public async Task<PayslipEmailResponse> ExecuteAsync(
        SendPayslipByEmailRequest command,
        CancellationToken cancellationToken = default
    )
    {
        var payslip = await payslips.GetByIdAsync(command.PayslipId, cancellationToken);
        if (payslip is null || payslip.CompanyId != companyScope.CurrentCompanyId)
            throw new DomainException("The payslip does not exist.");
        if (payslip.Status is not (PayslipStatus.Validated or PayslipStatus.Paid) || payslip.Result is null)
            throw new DomainException("Only a validated or paid payslip can be sent.");

        var employee = await employees.GetByIdAsync(payslip.EmployeeId, cancellationToken)
            ?? throw new DomainException("The employee does not exist.");
        var message = composer.Compose(payslip, employee);
        var sent = await email.SendAsync(message, cancellationToken);
        return new PayslipEmailResponse(payslip.Id, message.ToAddress, sent.ProviderMessageId);
    }
}
