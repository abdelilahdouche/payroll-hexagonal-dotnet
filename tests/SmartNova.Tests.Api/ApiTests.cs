using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace SmartNova.Tests.Api;

/// <summary>The real API started in memory: routing, company header, error translation, and the whole path down to the (fake) e-mail provider.</summary>
public class ApiTests : IDisposable
{
    private readonly FakeEmailSender _email = new();
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly Guid _company = Guid.NewGuid();

    public ApiTests()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("InMemoryDatabase", $"ApiTests_{Guid.NewGuid():N}");
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IEmailSender>();
                services.AddSingleton<IEmailSender>(_email);
            });
        });
        _client = _factory.CreateClient(
            new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") }
        );
        _client.DefaultRequestHeaders.Add("X-Company-Id", _company.ToString());
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private static SaveEmployeeRequest NewEmployee(
        string number = "MAT-000001",
        string? email = "ali.alaoui@example.com"
    ) =>
        new(
            null,
            number,
            "Ali",
            "Alaoui",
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
            [new SalaryRevisionRequest(Guid.Empty, new DateTime(2024, 1, 1), 8000m, null)],
            []
        );

    private async Task<EmployeeResponse> CreateEmployeeAsync(
        string number = "MAT-000001",
        string? email = "ali.alaoui@example.com"
    )
    {
        var response = await _client.PostAsJsonAsync("/api/employees", NewEmployee(number, email));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<EmployeeResponse>())!;
    }

    [Fact]
    public async Task A_request_without_the_company_header_is_refused()
    {
        using var anonymous = _factory.CreateClient(
            new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") }
        );

        var response = await anonymous.GetAsync($"/api/employees/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("X-Company-Id", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task An_employee_is_created_then_read_back_and_a_duplicate_number_is_a_400()
    {
        var created = await CreateEmployeeAsync();

        var read = await _client.GetFromJsonAsync<EmployeeResponse>($"/api/employees/{created.Id}");
        Assert.Equal("MAT-000001", read!.Number);
        Assert.Equal(8000m, read.Salaries.Single().BaseSalary);

        var duplicate = await _client.PostAsJsonAsync("/api/employees", NewEmployee());
        Assert.Equal(HttpStatusCode.BadRequest, duplicate.StatusCode);
        Assert.Contains("already used", await duplicate.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task The_employees_are_listed_by_number_and_the_search_filters_them()
    {
        await CreateEmployeeAsync("MAT-000002");
        await CreateEmployeeAsync("MAT-000001");

        var all = await _client.GetFromJsonAsync<List<EmployeeResponse>>("/api/employees");
        var none = await _client.GetFromJsonAsync<List<EmployeeResponse>>("/api/employees?search=zzz");

        Assert.Equal(["MAT-000001", "MAT-000002"], all!.Select(e => e.Number));
        Assert.Empty(none!);
    }

    [Fact]
    public async Task An_unknown_employee_is_a_404_and_the_employee_of_another_company_too()
    {
        var created = await CreateEmployeeAsync();
        using var other = _factory.CreateClient(
            new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") }
        );
        other.DefaultRequestHeaders.Add("X-Company-Id", Guid.NewGuid().ToString());

        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/employees/{Guid.NewGuid()}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync($"/api/employees/{created.Id}")).StatusCode);
    }

    [Fact]
    public async Task A_draft_payslip_cannot_be_e_mailed_and_nothing_leaves()
    {
        var employee = await CreateEmployeeAsync();
        var payslip = await (
            await _client.PostAsJsonAsync("/api/payslips", new CreatePayslipRequest(employee.Id, Guid.NewGuid()))
        ).Content.ReadFromJsonAsync<PayslipResponse>();

        var response = await _client.PostAsync($"/api/payslips/{payslip!.Id}/send-email", null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(_email.Sent);
    }

    [Fact]
    public async Task A_validated_payslip_is_e_mailed_through_the_port()
    {
        var employee = await CreateEmployeeAsync();
        var payslip = await CalculatedPayslipAsync(employee.Id);

        var validate = await _client.PostAsJsonAsync(
            $"/api/payslips/{payslip.Id}/status",
            new { Action = PayslipAction.Validate }
        );
        Assert.Equal(HttpStatusCode.OK, validate.StatusCode);
        var response = await _client.PostAsync($"/api/payslips/{payslip.Id}/send-email", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = (await response.Content.ReadFromJsonAsync<PayslipEmailResponse>())!;
        Assert.Equal(("ali.alaoui@example.com", "fake-1"), (body.SentTo, body.ProviderMessageId));
        Assert.Equal("ali.alaoui@example.com", Assert.Single(_email.Sent).ToAddress);
    }

    [Fact]
    public async Task A_provider_failure_is_a_502_so_that_the_caller_can_retry()
    {
        var employee = await CreateEmployeeAsync();
        var payslip = await CalculatedPayslipAsync(employee.Id);
        await _client.PostAsJsonAsync($"/api/payslips/{payslip.Id}/status", new { Action = PayslipAction.Validate });
        _email.Failure = new EmailDeliveryException("Mailjet could not be reached.");

        var response = await _client.PostAsync($"/api/payslips/{payslip.Id}/send-email", null);

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.Contains("could not be reached", await response.Content.ReadAsStringAsync());
    }

    // The calculation is not part of this extract: the result is stored through the repository of the running API, as the calculation use case would
    private async Task<PayslipResponse> CalculatedPayslipAsync(Guid employeeId)
    {
        var created = (
            await (
                await _client.PostAsJsonAsync("/api/payslips", new CreatePayslipRequest(employeeId, Guid.NewGuid()))
            ).Content.ReadFromJsonAsync<PayslipResponse>()
        )!;
        using var scope = _factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<ICompanyScopeSelector>().Select(_company);
        var payslips = scope.ServiceProvider.GetRequiredService<IPayslipRepository>();
        var payslip = (await payslips.GetByIdAsync(created.Id))!;
        payslip.ApplyResult(TestData.Result(), Guid.NewGuid(), Guid.NewGuid(), ParameterStatus.Validated);
        await payslips.SaveAsync(payslip);
        return created;
    }
}
