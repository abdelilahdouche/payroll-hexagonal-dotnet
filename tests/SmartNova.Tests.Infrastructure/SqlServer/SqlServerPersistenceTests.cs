using Microsoft.EntityFrameworkCore;

namespace SmartNova.Tests.Infrastructure.SqlServer;

/// <summary>What the EF in-memory provider cannot check, on a real SQL Server (Testcontainers).</summary>
[Collection(SqlServerCollection.Name)]
public class SqlServerPersistenceTests(SqlServerFixture sql)
{
    private NovaHost NewHost() => new(connectionString: sql.ConnectionString);

    [DockerFact]
    public async Task The_etag_is_a_real_rowversion_that_changes_with_each_save()
    {
        await using var host = NewHost();

        var first = await host.SaveEmployeeAsync();
        var second = await host.SaveEmployeeAsync(id: first.Id, lastName: "Alaoui-Benani", etag: first.Etag);

        Assert.False(string.IsNullOrEmpty(first.Etag));
        Assert.NotEqual(first.Etag, second.Etag);
    }

    [DockerFact]
    public async Task A_save_made_on_a_stale_version_is_refused_by_the_database()
    {
        await using var host = NewHost();
        var saved = await host.SaveEmployeeAsync();

        // Two users load the same version; the first one saves, the second one still holds the old version
        await host.WithAsync<IEmployeeRepository, bool>(async employees =>
        {
            var userA = (await employees.GetByIdAsync(saved.Id))!;
            var userB = (await employees.GetByIdAsync(saved.Id))!;
            userA.Rename("Ali", "Premier");
            await employees.SaveAsync(userA);

            userB.Rename("Ali", "Second");
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => employees.SaveAsync(userB));
            return true;
        });
    }

    [DockerFact]
    public async Task The_use_case_refuses_the_old_etag_after_another_user_saved()
    {
        await using var host = NewHost();
        var loaded = await host.SaveEmployeeAsync();
        await host.SaveEmployeeAsync(id: loaded.Id, lastName: "Premier", etag: loaded.Etag);

        await Assert.ThrowsAsync<DomainException>(() =>
            host.SaveEmployeeAsync(id: loaded.Id, lastName: "Second", etag: loaded.Etag)
        );
    }

    [DockerFact]
    public async Task The_employee_number_is_unique_in_the_company_by_an_index()
    {
        await using var host = NewHost();
        await host.SaveEmployeeAsync();

        // The use case checks first; saving through the repository shows the index is the real guard
        await host.WithAsync<IEmployeeRepository, bool>(async employees =>
        {
            var twin = new Employee(host.CompanyId, "MAT-000001", "Autre", "Salarié", new DateTime(2024, 1, 1));
            twin.ReplaceContracts([
                new Contract(
                    Guid.Empty,
                    ContractType.Permanent,
                    new DateTime(2024, 1, 1),
                    null,
                    Guid.NewGuid(),
                    PaymentFrequency.Monthly,
                    "",
                    null
                ),
            ]);
            await Assert.ThrowsAsync<DbUpdateException>(() => employees.SaveAsync(twin));
            return true;
        });
    }

    [DockerFact]
    public async Task The_same_number_is_allowed_in_another_company()
    {
        await using var first = NewHost();
        await using var second = NewHost();

        await first.SaveEmployeeAsync();
        var other = await second.SaveEmployeeAsync();

        Assert.Equal("MAT-000001", other.Number);
    }

    [DockerFact]
    public async Task There_is_one_payslip_per_employee_period_and_fortnight_by_an_index()
    {
        await using var host = NewHost();
        var employee = await host.SaveEmployeeAsync();
        var period = Guid.NewGuid();
        await host.Run<ICreatePayslipUseCase, PayslipResponse>(s =>
            s.ExecuteAsync(new CreatePayslipRequest(employee.Id, period))
        );

        await host.WithAsync<IPayslipRepository, bool>(async payslips =>
        {
            var duplicate = new Payslip(host.CompanyId, "BP-900001", employee.Id, period, 0);
            await Assert.ThrowsAsync<DbUpdateException>(() => payslips.SaveAsync(duplicate));
            return true;
        });
    }

    [DockerFact]
    public async Task The_payslip_number_is_unique_in_the_company_so_a_numbering_race_ends_in_a_refusal()
    {
        await using var host = NewHost();
        var employee = await host.SaveEmployeeAsync();
        await host.Run<ICreatePayslipUseCase, PayslipResponse>(s =>
            s.ExecuteAsync(new CreatePayslipRequest(employee.Id, Guid.NewGuid()))
        );

        await host.WithAsync<IPayslipRepository, bool>(async payslips =>
        {
            var sameNumber = new Payslip(host.CompanyId, "BP-000001", employee.Id, Guid.NewGuid(), 0);
            await Assert.ThrowsAsync<DbUpdateException>(() => payslips.SaveAsync(sameNumber));
            return true;
        });
    }

    [DockerFact]
    public async Task The_search_ignores_the_case_with_the_default_collation_of_sql_server()
    {
        await using var host = NewHost();
        await host.SaveEmployeeAsync(lastName: "Benani");

        var found = await host.Run<IListEmployeesUseCase, IReadOnlyList<EmployeeResponse>>(s =>
            s.ExecuteAsync(new ListEmployeesRequest("benani"))
        );

        Assert.Single(found);
    }

    [DockerFact]
    public async Task A_payslip_is_saved_and_read_back_whole_with_its_lines_and_audit_dates()
    {
        await using var host = NewHost();
        var employee = await host.SaveEmployeeAsync();

        var calculated = await host.PayslipAtAsync(employee.Id, PayslipStatus.Validated, net: 7000m);

        var stored = await host.WithAsync<IPayslipRepository, Payslip>(async payslips =>
            (await payslips.GetByIdAsync(calculated.Id))!
        );
        Assert.Equal(PayslipStatus.Validated, stored.Status);
        Assert.Equal(7000m, stored.Result!.NetSalary);
        Assert.NotEmpty(stored.Result.Lines);
        Assert.Equal(host.Clock.GetUtcNow().UtcDateTime, stored.ValidatedAt);
    }
}
