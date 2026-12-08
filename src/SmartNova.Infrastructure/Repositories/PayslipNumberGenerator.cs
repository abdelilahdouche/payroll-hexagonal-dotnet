namespace SmartNova.Infrastructure.Repositories;

/// <summary>EF Core adapter of <see cref="IPayslipNumberGenerator"/>.</summary>
public sealed class PayslipNumberGenerator(SmartNovaDbContext context, ICompanyScopeProvider companyScope)
    : IPayslipNumberGenerator
{
    private const string Prefix = "BP-";

    public async Task<string> NextAsync(CancellationToken cancellationToken = default)
    {
        var numbers = await context
            .Payslips.AsNoTracking()
            .Where(x => x.CompanyId == companyScope.CurrentCompanyId && x.Number.StartsWith(Prefix))
            .Select(x => x.Number)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        var highest = numbers
            .Select(n => int.TryParse(n.AsSpan(Prefix.Length), out var value) ? value : 0)
            .DefaultIfEmpty(0)
            .Max();
        return $"{Prefix}{highest + 1:000000}";
    }
}
