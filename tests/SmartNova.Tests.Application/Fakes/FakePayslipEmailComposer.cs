namespace SmartNova.Tests.Application.Fakes;

/// <summary>A composer with a fixed text: the use case is tested without depending on the wording.</summary>
internal sealed class FakePayslipEmailComposer : IPayslipEmailComposer
{
    public EmailMessage Compose(Payslip payslip, Employee employee) =>
        new(employee.Email!, employee.FullName, "subject", "body");
}
