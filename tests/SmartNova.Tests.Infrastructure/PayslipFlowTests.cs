namespace SmartNova.Tests.Infrastructure;

/// <summary>The payslip use cases through the real EF Core adapter: header columns, lines table, JSON snapshot, status and uniqueness.</summary>
public class PayslipFlowTests
{
    [Fact]
    public async Task A_payslip_is_created_as_a_draft_with_the_next_number()
    {
        await using var host = new NovaHost();
        var employee = await host.SaveEmployeeAsync();

        var first = await host.Run<ICreatePayslipUseCase, PayslipResponse>(s =>
            s.ExecuteAsync(new CreatePayslipRequest(employee.Id, Guid.NewGuid()))
        );
        var second = await host.Run<ICreatePayslipUseCase, PayslipResponse>(s =>
            s.ExecuteAsync(new CreatePayslipRequest(employee.Id, Guid.NewGuid()))
        );

        Assert.Equal(
            ("BP-000001", PayslipStatus.Draft, null),
            (first.Number, first.Status, first.NetSalary as decimal?)
        );
        Assert.Equal("BP-000002", second.Number);
    }

    [Fact]
    public async Task There_is_one_payslip_per_employee_period_and_fortnight()
    {
        await using var host = new NovaHost();
        var employee = await host.SaveEmployeeAsync();
        var period = Guid.NewGuid();

        await host.Run<ICreatePayslipUseCase, PayslipResponse>(s =>
            s.ExecuteAsync(new CreatePayslipRequest(employee.Id, period))
        );

        await Assert.ThrowsAsync<DomainException>(() =>
            host.Run<ICreatePayslipUseCase, PayslipResponse>(s =>
                s.ExecuteAsync(new CreatePayslipRequest(employee.Id, period))
            )
        );
        // The second fortnight of the same month is another payslip
        await host.Run<ICreatePayslipUseCase, PayslipResponse>(s =>
            s.ExecuteAsync(new CreatePayslipRequest(employee.Id, period, Fortnight: 1))
        );
    }

    [Fact]
    public async Task A_payslip_for_an_unknown_employee_is_refused()
    {
        await using var host = new NovaHost();

        await Assert.ThrowsAsync<DomainException>(() =>
            host.Run<ICreatePayslipUseCase, PayslipResponse>(s =>
                s.ExecuteAsync(new CreatePayslipRequest(Guid.NewGuid(), Guid.NewGuid()))
            )
        );
    }

    [Fact]
    public async Task The_result_of_a_calculation_is_stored_with_its_lines_and_snapshot_and_read_back_identical()
    {
        await using var host = new NovaHost();
        var employee = await host.SaveEmployeeAsync();
        var payslip = await host.PayslipAtAsync(employee.Id, PayslipStatus.Calculated, net: 7123.45m);

        var stored = await host.WithAsync<IPayslipRepository, Payslip>(async r => (await r.GetByIdAsync(payslip.Id))!);

        Assert.Equal(PayslipStatus.Calculated, stored.Status);
        Assert.Equal(NovaHost.Result(7123.45m), stored.Result, new PayrollResultComparer());
        Assert.Equal(["BASE", "CNSS"], stored.Result!.Lines.Select(l => l.Code));
        Assert.Equal(20m, stored.Result.Snapshot.ProfessionalExpenseRate);
        Assert.Equal(ParameterStatus.Validated, stored.LegalParametersStatus);
    }

    [Fact]
    public async Task Recalculating_replaces_the_lines_instead_of_adding_to_them()
    {
        await using var host = new NovaHost();
        var employee = await host.SaveEmployeeAsync();
        var payslip = await host.PayslipAtAsync(employee.Id, PayslipStatus.Calculated);

        await host.WithAsync<IPayslipRepository, bool>(async r =>
        {
            var again = (await r.GetByIdAsync(payslip.Id))!;
            again.ApplyResult(
                NovaHost.Result(6000m) with
                {
                    Lines = [new PayrollLine("BASE", "Salaire de base", LineCategory.Earning, 26m, 307.69m, 8000m, 0m)],
                },
                Guid.NewGuid(),
                Guid.NewGuid(),
                ParameterStatus.Validated
            );
            await r.SaveAsync(again);
            return true;
        });

        var stored = await host.WithAsync<IPayslipRepository, Payslip>(async r => (await r.GetByIdAsync(payslip.Id))!);
        Assert.Equal(["BASE"], stored.Result!.Lines.Select(l => l.Code));
        Assert.Equal(6000m, stored.Result.NetSalary);
    }

    [Fact]
    public async Task Validating_freezes_the_payslip_and_the_status_follows_the_domain_transitions()
    {
        await using var host = new NovaHost();
        var employee = await host.SaveEmployeeAsync();
        var draft = await host.PayslipAtAsync(employee.Id, PayslipStatus.Draft);

        // A draft has nothing to validate
        await Assert.ThrowsAsync<DomainException>(() =>
            host.Run<IChangePayslipStatusUseCase, PayslipResponse>(s =>
                s.ExecuteAsync(new ChangePayslipStatusRequest(draft.Id, PayslipAction.Validate))
            )
        );

        var paid = await host.PayslipAtAsync(employee.Id, PayslipStatus.Paid);
        Assert.Equal(PayslipStatus.Paid, paid.Status);
        await Assert.ThrowsAsync<DomainException>(() =>
            host.Run<IChangePayslipStatusUseCase, PayslipResponse>(s =>
                s.ExecuteAsync(new ChangePayslipStatusRequest(paid.Id, PayslipAction.BackToCalculated))
            )
        );
        var validated = await host.Run<IChangePayslipStatusUseCase, PayslipResponse>(s =>
            s.ExecuteAsync(new ChangePayslipStatusRequest(paid.Id, PayslipAction.UndoPaid))
        );
        Assert.Equal(PayslipStatus.Validated, validated.Status);
    }

    [Fact]
    public async Task A_payslip_of_another_company_cannot_be_changed()
    {
        await using var host = new NovaHost();
        var employee = await host.SaveEmployeeAsync();
        var payslip = await host.PayslipAtAsync(employee.Id, PayslipStatus.Calculated);

        host.Select(Guid.NewGuid());

        await Assert.ThrowsAsync<DomainException>(() =>
            host.Run<IChangePayslipStatusUseCase, PayslipResponse>(s =>
                s.ExecuteAsync(new ChangePayslipStatusRequest(payslip.Id, PayslipAction.Validate))
            )
        );
    }
}
