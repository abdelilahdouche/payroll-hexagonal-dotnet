namespace SmartNova.Tests.Application;

/// <summary>The use case alone, with the ports faked by hand: no database, no HTTP, no provider, and not even the real wording.</summary>
public class SendPayslipByEmailUseCaseTests
{
    private static SendPayslipByEmailUseCase UseCase(Employee employee, Payslip payslip, IEmailSender sender) =>
        new(
            new FakePayslipRepository(payslip),
            new FakeEmployeeRepository(employee),
            new FakePayslipEmailComposer(),
            sender,
            new FakeCompanyScope()
        );

    [Fact]
    public async Task A_validated_payslip_is_sent_to_the_employee_through_the_port()
    {
        var employee = TestData.Employee();
        var payslip = TestData.Payslip(employee.Id, PayslipStatus.Validated);
        var sender = new FakeEmailSender();

        var result = await UseCase(employee, payslip, sender).ExecuteAsync(new SendPayslipByEmailRequest(payslip.Id));

        var message = Assert.Single(sender.Sent);
        Assert.Equal(("ali.alaoui@example.com", "subject"), (message.ToAddress, message.Subject));
        Assert.Equal(("ali.alaoui@example.com", "fake-1"), (result.SentTo, result.ProviderMessageId));
    }

    [Theory]
    [InlineData(PayslipStatus.Draft)]
    [InlineData(PayslipStatus.Calculated)]
    public async Task A_payslip_that_is_not_validated_yet_is_never_sent(PayslipStatus status)
    {
        var employee = TestData.Employee();
        var payslip = TestData.Payslip(employee.Id, status);
        var sender = new FakeEmailSender();

        await Assert.ThrowsAsync<DomainException>(() =>
            UseCase(employee, payslip, sender).ExecuteAsync(new SendPayslipByEmailRequest(payslip.Id))
        );

        Assert.Empty(sender.Sent);
    }

    [Fact]
    public async Task A_payslip_of_another_company_looks_like_it_does_not_exist()
    {
        var employee = TestData.Employee();
        var other = new Payslip(Guid.NewGuid(), "BP-000009", employee.Id, Guid.NewGuid(), 0);
        var sender = new FakeEmailSender();

        await Assert.ThrowsAsync<DomainException>(() =>
            UseCase(employee, other, sender).ExecuteAsync(new SendPayslipByEmailRequest(other.Id))
        );

        Assert.Empty(sender.Sent);
    }

    [Fact]
    public async Task A_failure_of_the_provider_goes_up_as_a_delivery_exception()
    {
        var employee = TestData.Employee();
        var payslip = TestData.Payslip(employee.Id, PayslipStatus.Validated);
        var sender = new FakeEmailSender { Failure = new EmailDeliveryException("Mailjet could not be reached.") };

        await Assert.ThrowsAsync<EmailDeliveryException>(() =>
            UseCase(employee, payslip, sender).ExecuteAsync(new SendPayslipByEmailRequest(payslip.Id))
        );
    }
}
