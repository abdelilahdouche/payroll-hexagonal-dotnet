namespace SmartNova.Tests.Infrastructure;

public class PayslipNumberGeneratorTests
{
    [Fact]
    public async Task The_first_number_of_a_company_is_one()
    {
        await using var host = new NovaHost();

        Assert.Equal("BP-000001", await host.WithAsync<IPayslipNumberGenerator, string>(g => g.NextAsync()));
    }

    [Fact]
    public async Task The_next_number_follows_the_highest_one()
    {
        await using var host = new NovaHost();
        var employee = await host.SaveEmployeeAsync();
        await host.PayslipAtAsync(employee.Id, PayslipStatus.Draft);
        await host.PayslipAtAsync(employee.Id, PayslipStatus.Draft);

        Assert.Equal("BP-000003", await host.WithAsync<IPayslipNumberGenerator, string>(g => g.NextAsync()));
    }

    [Fact]
    public async Task Another_company_numbers_from_one_again()
    {
        await using var host = new NovaHost();
        var employee = await host.SaveEmployeeAsync();
        await host.PayslipAtAsync(employee.Id, PayslipStatus.Draft);

        host.Select(Guid.NewGuid());

        Assert.Equal("BP-000001", await host.WithAsync<IPayslipNumberGenerator, string>(g => g.NextAsync()));
    }
}
