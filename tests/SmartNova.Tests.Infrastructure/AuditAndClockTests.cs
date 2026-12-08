namespace SmartNova.Tests.Infrastructure;

/// <summary>Time comes from the injected <see cref="TimeProvider"/>.</summary>
public class AuditAndClockTests
{
    private static readonly DateTime Start = new(2025, 6, 15, 10, 30, 0, DateTimeKind.Utc);

    [Fact]
    public async Task Validating_a_payslip_stores_the_date_of_the_clock()
    {
        await using var host = new NovaHost();
        var employee = await host.SaveEmployeeAsync();
        var payslip = await host.PayslipAtAsync(employee.Id, PayslipStatus.Validated);

        var stored = await host.WithAsync<IPayslipRepository, Payslip>(async payslips =>
            (await payslips.GetByIdAsync(payslip.Id))!
        );

        Assert.Equal(Start, stored.ValidatedAt);
    }

    [Fact]
    public async Task The_audit_dates_are_stamped_on_creation_and_the_update_date_follows_the_clock()
    {
        await using var host = new NovaHost();
        var saved = await host.SaveEmployeeAsync();

        host.Clock.Advance(TimeSpan.FromHours(2));
        await host.SaveEmployeeAsync(id: saved.Id, lastName: "Alaoui-Benani");

        var stored = await host.WithAsync<IEmployeeRepository, Employee>(async employees =>
            (await employees.GetByIdAsync(saved.Id))!
        );
        Assert.Equal(Start, stored.CreatedAt);
        Assert.Equal(Start.AddHours(2), stored.UpdatedAt);
        Assert.Equal("system", stored.UpdatedBy);
    }

    [Fact]
    public async Task A_change_of_the_history_alone_still_moves_the_update_date()
    {
        await using var host = new NovaHost();
        var saved = await host.SaveEmployeeAsync();

        host.Clock.Advance(TimeSpan.FromDays(1));
        await host.SaveEmployeeAsync(
            id: saved.Id,
            salaries:
            [
                saved.Salaries.Single().ToRequest(),
                new SalaryRevisionRequest(Guid.Empty, new DateTime(2025, 1, 1), 8500m, null),
            ]
        );

        var stored = await host.WithAsync<IEmployeeRepository, Employee>(async employees =>
            (await employees.GetByIdAsync(saved.Id))!
        );
        Assert.Equal(Start.AddDays(1), stored.UpdatedAt);
    }
}
