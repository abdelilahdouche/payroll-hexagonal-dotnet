namespace SmartNova.Tests.Domain;

public class EmployeeTests
{
    [Fact]
    public void An_employee_needs_a_number_a_name_and_a_hire_date()
    {
        Assert.Throws<DomainException>(() =>
            new Employee(TestData.CompanyId, " ", "Ali", "Alaoui", new DateTime(2024, 1, 1))
        );
        Assert.Throws<DomainException>(() =>
            new Employee(TestData.CompanyId, "MAT-1", "", "Alaoui", new DateTime(2024, 1, 1))
        );
        Assert.Throws<DomainException>(() =>
            new Employee(Guid.Empty, "MAT-1", "Ali", "Alaoui", new DateTime(2024, 1, 1))
        );
    }

    [Fact]
    public void The_contract_and_the_salary_are_found_by_date_and_a_raise_never_overwrites_the_history()
    {
        var employee = TestData.Employee();
        employee.AddSalaryRevision(new DateTime(2025, 3, 1), 9000m, "Augmentation");

        Assert.Equal(8000m, employee.SalaryOn(new DateTime(2025, 2, 28))!.BaseSalary);
        Assert.Equal(9000m, employee.SalaryOn(new DateTime(2025, 3, 1))!.BaseSalary);
        Assert.Null(employee.SalaryOn(new DateTime(2023, 12, 31)));
        Assert.NotNull(employee.ContractOn(new DateTime(2025, 5, 5)));
        Assert.Equal(2, employee.Salaries.Count);
    }

    [Fact]
    public void Contracts_cannot_overlap()
    {
        var employee = TestData.Employee();

        Assert.Throws<DomainException>(() =>
            employee.AddContract(
                ContractType.Idmaj,
                new DateTime(2025, 1, 1),
                null,
                TestData.ProfileId,
                PaymentFrequency.Monthly,
                null
            )
        );
        Assert.Throws<DomainException>(() =>
            employee.ReplaceContracts([
                new Contract(
                    Guid.Empty,
                    ContractType.Permanent,
                    new DateTime(2024, 1, 1),
                    new DateTime(2024, 12, 31),
                    TestData.ProfileId,
                    PaymentFrequency.Monthly,
                    "",
                    null
                ),
                new Contract(
                    Guid.Empty,
                    ContractType.Permanent,
                    new DateTime(2024, 12, 31),
                    null,
                    TestData.ProfileId,
                    PaymentFrequency.Monthly,
                    "",
                    null
                ),
            ])
        );
    }

    [Fact]
    public void Terminating_an_employee_ends_the_open_contract_and_only_once()
    {
        var employee = TestData.Employee();

        employee.Terminate(new DateTime(2025, 6, 30), "Démission");

        Assert.False(employee.IsActive);
        Assert.Equal(EmployeeSituation.Outgoing, employee.Situation);
        Assert.Equal(new DateTime(2025, 6, 30), employee.Contracts.Single().EndDate);
        Assert.Throws<DomainException>(() => employee.Terminate(new DateTime(2025, 7, 1), null));
    }

    [Fact]
    public void The_salary_history_refuses_a_date_already_used_and_a_negative_amount()
    {
        var employee = TestData.Employee();

        Assert.Throws<DomainException>(() => employee.AddSalaryRevision(new DateTime(2024, 1, 1), 9000m, null));
        Assert.Throws<DomainException>(() => employee.AddSalaryRevision(new DateTime(2025, 1, 1), -1m, null));
    }

    [Fact]
    public void Renaming_trims_the_names_and_refuses_a_blank_one()
    {
        var employee = TestData.Employee();

        employee.Rename("  Sara ", " Benani ");

        Assert.Equal("Benani Sara", employee.FullName);
        Assert.Throws<DomainException>(() => employee.Rename("", "Benani"));
        Assert.Throws<DomainException>(() => employee.Rename("Sara", " "));
    }

    [Fact]
    public void The_e_mail_can_be_changed_removed_and_must_look_like_an_address()
    {
        var employee = TestData.Employee();

        employee.ChangeEmail("sara@example.com");
        Assert.Equal("sara@example.com", employee.Email);
        employee.ChangeEmail(" ");
        Assert.Null(employee.Email);
        Assert.Throws<DomainException>(() => employee.ChangeEmail("not-an-address"));
    }
}
