using SmartNova.Application.Mapping;

namespace SmartNova.Tests.Infrastructure;

/// <summary>The real Infrastructure on the EF in-memory provider, with the use cases behind their own interfaces and a fake e-mail sender.</summary>
internal sealed class NovaHost : IAsyncDisposable
{
    private readonly ServiceProvider _provider;

    public Guid CompanyId { get; }

    public FakeEmailSender Email { get; } = new();

    /// <summary>The clock of the host: set before the infrastructure so that the real <c>TimeProvider.System</c> is not used.</summary>
    public FixedTimeProvider Clock { get; } = new(new DateTime(2025, 6, 15, 10, 30, 0, DateTimeKind.Utc));

    /// <param name="connectionString">A real SQL Server (see the SqlServer folder); null keeps the EF in-memory provider.</param>
    public NovaHost(Guid? companyId = null, string? connectionString = null)
    {
        CompanyId = companyId ?? Guid.NewGuid();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["CurrentCompanyId"] = CompanyId.ToString(),
                    ["InMemoryDatabase"] = $"SmartNovaTests_{Guid.NewGuid():N}",
                    ["ConnectionStrings:SmartNova"] = connectionString,
                }
            )
            .Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddSingleton<TimeProvider>(Clock);
        services.AddSmartNovaInfrastructure(configuration);
        services.AddApplicationServices();
        services.AddSingleton<IEmailSender>(Email);
        _provider = services.BuildServiceProvider();
        _provider.InitializeSmartNovaDatabaseAsync().GetAwaiter().GetResult();
    }

    /// <summary>Runs a use case in a scope of its own, like a request: <c>host.Run&lt;ICreatePayslipUseCase, PayslipResponse&gt;(s =&gt; s.ExecuteAsync(request))</c>.</summary>
    public Task<TResult> Run<TUseCase, TResult>(Func<TUseCase, Task<TResult>> call)
        where TUseCase : notnull => WithAsync(call);

    /// <summary>Runs something with a service of the infrastructure (a scope of its own), such as a repository.</summary>
    public async Task<T> WithAsync<TUseCase, T>(Func<TUseCase, Task<T>> action)
        where TUseCase : notnull
    {
        using var scope = _provider.CreateScope();
        return await action(scope.ServiceProvider.GetRequiredService<TUseCase>());
    }

    /// <summary>Opens another company of the database (the use cases then work on it).</summary>
    public void Select(Guid companyId) => _provider.GetRequiredService<ICompanyScopeSelector>().Select(companyId);

    public Task<EmployeeResponse> SaveEmployeeAsync(
        string number = "MAT-000001",
        string firstName = "Ali",
        string lastName = "Alaoui",
        string? email = "ali.alaoui@example.com",
        decimal salary = 8000m,
        Guid? id = null,
        string? etag = null,
        IReadOnlyList<SalaryRevisionRequest>? salaries = null
    ) =>
        Run<ISaveEmployeeUseCase, EmployeeResponse>(s =>
            s.ExecuteAsync(
                new SaveEmployeeRequest(
                    id,
                    number,
                    firstName,
                    lastName,
                    email,
                    new DateTime(2024, 1, 1),
                    [
                        new ContractRequest(
                            Guid.Empty,
                            ContractType.Permanent,
                            new DateTime(2024, 1, 1),
                            null,
                            Guid.NewGuid(),
                            PaymentFrequency.Monthly,
                            ""
                        ),
                    ],
                    salaries ?? [new SalaryRevisionRequest(Guid.Empty, new DateTime(2024, 1, 1), salary, null)],
                    [new FamilySituationRequest(Guid.Empty, new DateTime(2024, 1, 1), MaritalStatus.Married, 2, 3)],
                    etag
                )
            )
        );

    /// <summary>Brings a payslip to the given status.</summary>
    public async Task<PayslipResponse> PayslipAtAsync(
        Guid employeeId,
        PayslipStatus status,
        decimal net = 7000m,
        Guid? periodId = null
    )
    {
        var created = await Run<ICreatePayslipUseCase, PayslipResponse>(s =>
            s.ExecuteAsync(new CreatePayslipRequest(employeeId, periodId ?? Guid.NewGuid()))
        );
        if (status == PayslipStatus.Draft)
            return created;

        await WithAsync<IPayslipRepository, bool>(async payslips =>
        {
            var payslip = (await payslips.GetByIdAsync(created.Id))!;
            payslip.ApplyResult(Result(net), Guid.NewGuid(), Guid.NewGuid(), ParameterStatus.Validated);
            await payslips.SaveAsync(payslip);
            return true;
        });
        var actions = status switch
        {
            PayslipStatus.Validated => [PayslipAction.Validate],
            PayslipStatus.Paid => [PayslipAction.Validate, PayslipAction.MarkPaid],
            _ => Array.Empty<PayslipAction>(),
        };
        var current = await WithAsync<IPayslipRepository, PayslipResponse>(async payslips =>
            (await payslips.GetByIdAsync(created.Id))!.ToResponse()
        );
        foreach (var action in actions)
            current = await Run<IChangePayslipStatusUseCase, PayslipResponse>(s =>
                s.ExecuteAsync(new ChangePayslipStatusRequest(created.Id, action))
            );
        return current;
    }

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
                new PayrollLine("CNSS", "CNSS", LineCategory.Contribution, 6000m, 4.48m, 268.8m, 0m),
            ],
            Snapshot: new PayrollSnapshot(20m, 20m, 400m, 0m, 0m, 0m, 0m, 71406.72m)
        );

    public async ValueTask DisposeAsync() => await _provider.DisposeAsync();
}
