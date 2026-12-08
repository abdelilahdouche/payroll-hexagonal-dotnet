namespace SmartNova.Tests.Application.Fakes;

internal sealed class FakeCompanyScope : ICompanyScopeProvider
{
    public Guid CurrentCompanyId { get; } = TestData.CompanyId;

    public string CurrentUserId => "tests";
}
