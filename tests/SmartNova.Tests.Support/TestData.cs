namespace SmartNova.Tests.Support;

public static class TestData
{
    public static readonly Guid CompanyId = Guid.NewGuid();
    public static readonly Guid ProfileId = Guid.NewGuid();

    /// <summary>The fixed instant of the tests: nothing reads the real clock.</summary>
    public static readonly DateTime Now = new(2025, 6, 15, 10, 30, 0, DateTimeKind.Utc);

    /// <summary>A permanent employee hired on 2024-01-01 at 8 000 DH.</summary>
    public static Employee Employee(string number = "MAT-000001", string? email = "ali.alaoui@example.com")
    {
        var employee = new Employee(CompanyId, number, "Ali", "Alaoui", new DateTime(2024, 1, 1));
        employee.UpdateIdentity(
            "Ali",
            "Alaoui",
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            email,
            null,
            null,
            null,
            null
        );
        employee.ReplaceContracts([
            new Contract(
                Guid.Empty,
                ContractType.Permanent,
                new DateTime(2024, 1, 1),
                null,
                ProfileId,
                PaymentFrequency.Monthly,
                "",
                null
            ),
        ]);
        employee.ReplaceSalaries([new SalaryRevision(Guid.Empty, new DateTime(2024, 1, 1), 8000m, null)]);
        return employee;
    }

    /// <summary>A calculation result with the given net: the engine is tested apart, here only what the payslip does with a result matters.</summary>
    public static PayrollResult Result(decimal net = 7000m) =>
        new(
            PaidDays: 26m,
            BaseSalary: 8000m,
            OvertimeAmount: 0m,
            SeniorityAmount: 0m,
            EarningsAmount: 0m,
            GrossSalary: 8000m,
            CnssBase: 8000m,
            CnssCeilinged: 6000m,
            CnssEmployee: 268.8m,
            AmoEmployee: 180.64m,
            TaxableGross: 8000m,
            ProfessionalExpenses: 1600m,
            NetTaxable: 5950.56m,
            IncomeTax: 300m,
            Css: 0m,
            FundsEmployee: 0m,
            Advance: 0m,
            NetBeforeRounding: net,
            Rounding: 0m,
            NetSalary: net,
            EmployerContributions: 1500m,
            TotalDeductions: 8000m - net,
            Lines:
            [
                new PayrollLine("BASE", "Salaire de base", LineCategory.Earning, 26m, 307.69m, 8000m, 0m, true, true),
            ],
            Snapshot: new PayrollSnapshot(20m, 20m, 400m, 0m, 0m, 0m, 0m, 71406.72m)
        );

    /// <summary>A payslip brought to the given status, the way the use cases do it.</summary>
    public static Payslip Payslip(Guid employeeId, PayslipStatus status, decimal net = 7000m)
    {
        var payslip = new Payslip(CompanyId, "BP-000001", employeeId, Guid.NewGuid(), 0);
        if (status == PayslipStatus.Draft)
            return payslip;
        payslip.ApplyResult(Result(net), ProfileId, Guid.NewGuid(), ParameterStatus.Validated);
        if (status == PayslipStatus.Calculated)
            return payslip;
        payslip.Apply(PayslipAction.Validate, TestData.Now, "user");
        if (status == PayslipStatus.Paid)
            payslip.Apply(PayslipAction.MarkPaid, TestData.Now);
        return payslip;
    }
}
