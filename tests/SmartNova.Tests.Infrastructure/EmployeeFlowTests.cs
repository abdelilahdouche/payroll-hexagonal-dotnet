namespace SmartNova.Tests.Infrastructure;

/// <summary>The employee use cases through the real EF Core adapter: what is saved is what is read back, history included.</summary>
public class EmployeeFlowTests
{
    [Fact]
    public async Task An_employee_is_saved_with_its_dated_history_and_read_back_whole()
    {
        await using var host = new NovaHost();

        var saved = await host.SaveEmployeeAsync(
            salaries:
            [
                new SalaryRevisionRequest(Guid.Empty, new DateTime(2024, 1, 1), 8000m, null),
                new SalaryRevisionRequest(Guid.Empty, new DateTime(2025, 3, 1), 9000m, "Augmentation"),
            ]
        );

        var read = (
            await host.Run<IGetEmployeeUseCase, EmployeeResponse?>(s =>
                s.ExecuteAsync(new GetEmployeeRequest(saved.Id))
            )
        )!;
        Assert.Equal(("MAT-000001", "Alaoui Ali"), (read.Number, read.FullName));
        Assert.Equal([8000m, 9000m], read.Salaries.Select(s => s.BaseSalary));
        Assert.Equal("Augmentation", read.Salaries[1].Reason);
        Assert.Equal(2, read.Families.Single().Children);
        Assert.NotEqual(Guid.Empty, read.Contracts.Single().Id);
    }

    [Fact]
    public async Task Updating_an_employee_keeps_the_children_that_stay_adds_the_new_ones_and_removes_the_others()
    {
        await using var host = new NovaHost();
        var first = await host.SaveEmployeeAsync();

        // The raise is kept from the first save (same id), a new one is added, the old contract line stays
        var updated = await host.SaveEmployeeAsync(
            id: first.Id,
            salaries:
            [
                first.Salaries.Single().ToRequest(),
                new SalaryRevisionRequest(Guid.Empty, new DateTime(2025, 1, 1), 8500m, "Revalorisation"),
            ]
        );

        Assert.Equal([8000m, 8500m], updated.Salaries.Select(s => s.BaseSalary));
        Assert.Equal(first.Salaries.Single().Id, updated.Salaries[0].Id);

        var reduced = await host.SaveEmployeeAsync(id: first.Id, salaries: [updated.Salaries[1].ToRequest()]);
        Assert.Equal([8500m], reduced.Salaries.Select(s => s.BaseSalary));
    }

    [Fact]
    public async Task The_number_is_unique_in_the_company_and_cannot_change()
    {
        await using var host = new NovaHost();
        var first = await host.SaveEmployeeAsync();

        await Assert.ThrowsAsync<DomainException>(() =>
            host.SaveEmployeeAsync(number: "MAT-000001", firstName: "Sara", lastName: "Benani")
        );
        await Assert.ThrowsAsync<DomainException>(() => host.SaveEmployeeAsync(number: "MAT-000002", id: first.Id));
    }

    [Fact]
    public async Task An_employee_needs_a_contract_and_a_salary()
    {
        await using var host = new NovaHost();

        await Assert.ThrowsAsync<DomainException>(() =>
            host.Run<ISaveEmployeeUseCase, EmployeeResponse>(s =>
                s.ExecuteAsync(
                    new SaveEmployeeRequest(
                        null,
                        "MAT-000009",
                        "Ali",
                        "Alaoui",
                        null,
                        new DateTime(2024, 1, 1),
                        [],
                        [],
                        []
                    )
                )
            )
        );
    }

    [Fact]
    public async Task A_stale_version_of_the_employee_is_refused()
    {
        await using var host = new NovaHost();
        var first = await host.SaveEmployeeAsync();

        // The in-memory provider has no rowversion (Etag is null): the check of the use case is exercised with an etag that is not the stored one.
        // The real concurrency token is covered on SQL Server only (see DECISIONS_TECHNIQUES.md).
        await Assert.ThrowsAsync<DomainException>(() => host.SaveEmployeeAsync(id: first.Id, etag: "AAAAAAAAB9E="));
    }

    [Fact]
    public async Task An_employee_of_another_company_is_invisible()
    {
        await using var host = new NovaHost();
        var mine = await host.SaveEmployeeAsync();

        host.Select(Guid.NewGuid());

        Assert.Null(
            await host.Run<IGetEmployeeUseCase, EmployeeResponse?>(s => s.ExecuteAsync(new GetEmployeeRequest(mine.Id)))
        );
        // The same number can exist in another company
        var other = await host.SaveEmployeeAsync();
        Assert.NotEqual(mine.Id, other.Id);
        Assert.Equal(
            [other.Id],
            (await host.WithAsync<IEmployeeRepository, IReadOnlyList<Employee>>(r => r.ListAsync(false, null))).Select(
                e => e.Id
            )
        );

        host.Select(host.CompanyId);
        Assert.Equal(
            [mine.Id],
            (await host.WithAsync<IEmployeeRepository, IReadOnlyList<Employee>>(r => r.ListAsync(false, null))).Select(
                e => e.Id
            )
        );
    }

    [Fact]
    public async Task The_search_finds_by_number_or_part_of_a_name()
    {
        await using var host = new NovaHost();
        await host.SaveEmployeeAsync("MAT-000001", "Ali", "Alaoui");
        await host.SaveEmployeeAsync("MAT-000002", "Sara", "Benani");
        // The case follows the database collation (SQL Server: ignored; the in-memory provider: respected), so the test types the name as it is written

        Assert.Equal(
            ["MAT-000002"],
            (
                await host.WithAsync<IEmployeeRepository, IReadOnlyList<Employee>>(r => r.ListAsync(true, "Benan"))
            ).Select(e => e.Number)
        );
        Assert.Equal(
            ["MAT-000001", "MAT-000002"],
            (await host.WithAsync<IEmployeeRepository, IReadOnlyList<Employee>>(r => r.ListAsync(true, "MAT-"))).Select(
                e => e.Number
            )
        );
    }

    [Fact]
    public async Task The_list_use_case_gives_the_employees_by_number_and_filters_on_the_search()
    {
        await using var host = new NovaHost();
        await host.SaveEmployeeAsync("MAT-000002", "Sara", "Benani");
        await host.SaveEmployeeAsync("MAT-000001", "Ali", "Alaoui");

        Assert.Equal(
            ["MAT-000001", "MAT-000002"],
            (
                await host.Run<IListEmployeesUseCase, IReadOnlyList<EmployeeResponse>>(s =>
                    s.ExecuteAsync(new ListEmployeesRequest())
                )
            ).Select(e => e.Number)
        );
        Assert.Equal(
            ["MAT-000002"],
            (
                await host.Run<IListEmployeesUseCase, IReadOnlyList<EmployeeResponse>>(s =>
                    s.ExecuteAsync(new ListEmployeesRequest("Benan"))
                )
            ).Select(e => e.Number)
        );
    }
}
