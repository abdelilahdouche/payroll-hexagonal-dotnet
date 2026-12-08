namespace SmartNova.Tests.Application;

/// <summary>The wording alone: what the employee reads, and what stops a message from being written.</summary>
public class PayslipEmailComposerTests
{
    private readonly PayslipEmailComposer _composer = new();

    [Fact]
    public void The_message_greets_the_employee_and_gives_the_number_and_the_net_pay_in_french_format()
    {
        var employee = TestData.Employee();
        var message = _composer.Compose(TestData.Payslip(employee.Id, PayslipStatus.Validated, net: 7123.5m), employee);

        Assert.Equal(
            ("ali.alaoui@example.com", "Alaoui Ali", "Votre bulletin de paie BP-000001"),
            (message.ToAddress, message.ToName, message.Subject)
        );
        Assert.StartsWith("Bonjour Ali,", message.TextBody);
        Assert.Contains("7 123,50 DH", message.TextBody.Replace(' ', ' '));
    }

    [Fact]
    public void An_employee_without_an_address_is_refused()
    {
        var employee = TestData.Employee(email: null);

        var error = Assert.Throws<DomainException>(() =>
            _composer.Compose(TestData.Payslip(employee.Id, PayslipStatus.Validated), employee)
        );

        Assert.Contains("e-mail", error.Message);
    }

    [Fact]
    public void A_payslip_without_a_result_has_nothing_to_announce()
    {
        var employee = TestData.Employee();

        Assert.Throws<DomainException>(() =>
            _composer.Compose(TestData.Payslip(employee.Id, PayslipStatus.Draft), employee)
        );
    }
}
