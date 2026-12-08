namespace SmartNova.Application.UseCases;

public sealed class CreatePayslipUseCase(
    IPayslipRepository payslips,
    IEmployeeRepository employees,
    IPayslipNumberGenerator numbers,
    ICompanyScopeProvider companyScope
) : ICreatePayslipUseCase
{
    public async Task<PayslipResponse> ExecuteAsync(
        CreatePayslipRequest command,
        CancellationToken cancellationToken = default
    )
    {
        _ = await employees.GetByIdAsync(command.EmployeeId, cancellationToken)
            ?? throw new DomainException("The employee does not exist.");
        if (await payslips.ExistsAsync(command.EmployeeId, command.PeriodId, command.Fortnight, cancellationToken))
            throw new DomainException("This employee already has a payslip for this period.");

        var payslip = new Payslip(
            companyScope.CurrentCompanyId,
            await numbers.NextAsync(cancellationToken),
            command.EmployeeId,
            command.PeriodId,
            command.Fortnight
        );
        await payslips.SaveAsync(payslip, cancellationToken);
        return (await payslips.GetByIdAsync(payslip.Id, cancellationToken) ?? payslip).ToResponse();
    }
}
