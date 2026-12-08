namespace SmartNova.Application.Ports;

/// <summary>Port: writes the e-mail that goes with a payslip. The wording changes for other reasons than the rules of sending, so it is not in the use case.</summary>
public interface IPayslipEmailComposer
{
    EmailMessage Compose(Payslip payslip, Employee employee);
}
