namespace SmartNova.Tests.Infrastructure;

/// <summary>The e-mail use case with the real repositories and a fake provider: the rules, then what leaves.</summary>
public class SendPayslipByEmailFlowTests
{
    [Fact]
    public async Task A_validated_payslip_is_e_mailed_to_the_address_of_the_employee_card()
    {
        await using var host = new NovaHost();
        var employee = await host.SaveEmployeeAsync(email: "ali.alaoui@example.com");
        var payslip = await host.PayslipAtAsync(employee.Id, PayslipStatus.Validated, net: 7123.5m);

        var sent = await host.Run<ISendPayslipByEmailUseCase, PayslipEmailResponse>(s =>
            s.ExecuteAsync(new SendPayslipByEmailRequest(payslip.Id))
        );

        var message = Assert.Single(host.Email.Sent);
        Assert.Equal("ali.alaoui@example.com", message.ToAddress);
        Assert.Equal("Alaoui Ali", message.ToName);
        Assert.Contains(payslip.Number, message.Subject);
        Assert.Contains("7", message.TextBody);
        Assert.Equal("fake-1", sent.ProviderMessageId);
    }

    [Fact]
    public async Task A_payslip_still_being_calculated_is_not_sent()
    {
        await using var host = new NovaHost();
        var employee = await host.SaveEmployeeAsync();
        var payslip = await host.PayslipAtAsync(employee.Id, PayslipStatus.Calculated);

        await Assert.ThrowsAsync<DomainException>(() =>
            host.Run<ISendPayslipByEmailUseCase, PayslipEmailResponse>(s =>
                s.ExecuteAsync(new SendPayslipByEmailRequest(payslip.Id))
            )
        );

        Assert.Empty(host.Email.Sent);
    }

    [Fact]
    public async Task An_employee_without_an_address_is_refused()
    {
        await using var host = new NovaHost();
        var employee = await host.SaveEmployeeAsync(email: null);
        var payslip = await host.PayslipAtAsync(employee.Id, PayslipStatus.Paid);

        var error = await Assert.ThrowsAsync<DomainException>(() =>
            host.Run<ISendPayslipByEmailUseCase, PayslipEmailResponse>(s =>
                s.ExecuteAsync(new SendPayslipByEmailRequest(payslip.Id))
            )
        );

        Assert.Contains("e-mail", error.Message);
        Assert.Empty(host.Email.Sent);
    }

    [Fact]
    public async Task A_failure_of_the_provider_leaves_the_payslip_untouched()
    {
        await using var host = new NovaHost();
        var employee = await host.SaveEmployeeAsync();
        var payslip = await host.PayslipAtAsync(employee.Id, PayslipStatus.Validated);
        host.Email.Failure = new EmailDeliveryException("Mailjet could not be reached.");

        await Assert.ThrowsAsync<EmailDeliveryException>(() =>
            host.Run<ISendPayslipByEmailUseCase, PayslipEmailResponse>(s =>
                s.ExecuteAsync(new SendPayslipByEmailRequest(payslip.Id))
            )
        );

        var stored = await host.WithAsync<IPayslipRepository, Payslip>(async r => (await r.GetByIdAsync(payslip.Id))!);
        Assert.Equal(PayslipStatus.Validated, stored.Status);
    }
}
