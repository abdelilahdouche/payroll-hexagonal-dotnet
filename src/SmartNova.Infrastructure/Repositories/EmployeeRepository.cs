using SmartNova.Infrastructure.Persistence;

namespace SmartNova.Infrastructure.Repositories;

/// <summary>EF Core adapter of <see cref="IEmployeeRepository"/>: reads untracked, saves a fresh copy, keeps the dated history in child tables.</summary>
public sealed class EmployeeRepository(SmartNovaDbContext context, ICompanyScopeProvider companyScope)
    : IEmployeeRepository
{
    private IQueryable<EmployeeEntity> Scoped() =>
        context
            .Employees.AsNoTracking()
            .Include(x => x.Contracts)
            .Include(x => x.Salaries)
            .Include(x => x.Families)
            .Where(x => x.CompanyId == companyScope.CurrentCompanyId);

    public async Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var e = await Scoped().FirstOrDefaultAsync(x => x.Id == id, cancellationToken).ConfigureAwait(false);
        return e?.ToDomain();
    }

    public async Task<IReadOnlyList<Employee>> ListAsync(
        bool activeOnly,
        string? text,
        CancellationToken cancellationToken = default
    )
    {
        var query = Scoped();
        if (activeOnly)
            query = query.Where(x => x.TerminationDate == null);
        if (text?.Trim() is { Length: > 0 } search)
            query = query.Where(x =>
                x.Number.Contains(search)
                || x.FirstName.Contains(search)
                || x.LastName.Contains(search)
                || (x.NationalId != null && x.NationalId.Contains(search))
                || (x.CnssNumber != null && x.CnssNumber.Contains(search))
            );
        var list = await query.OrderBy(x => x.Number).ToListAsync(cancellationToken).ConfigureAwait(false);
        return [.. list.Select(x => x.ToDomain())];
    }

    public Task<bool> NumberExistsAsync(string number, Guid? exceptId, CancellationToken cancellationToken = default) =>
        context
            .Employees.AsNoTracking()
            .AnyAsync(
                x => x.CompanyId == companyScope.CurrentCompanyId && x.Number == number && x.Id != exceptId,
                cancellationToken
            );

    public async Task SaveAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        var entity = employee.ToEntity();
        var existing = await context
            .Employees.Include(x => x.Contracts)
            .Include(x => x.Salaries)
            .Include(x => x.Families)
            .FirstOrDefaultAsync(x => x.Id == entity.Id, cancellationToken)
            .ConfigureAwait(false);
        if (existing is null)
        {
            entity.Etag = null;
            await context.Employees.AddAsync(entity, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            // The version the caller loaded must still be the stored one (optimistic concurrency: SQL Server rowversion)
            var original = entity.Etag;
            context.Entry(existing).CurrentValues.SetValues(entity);
            context.Entry(existing).Property(x => x.UpdatedAt).IsModified = true; // children may be the only change: the row must still be stamped
            if (original is not null)
                context.Entry(existing).Property(x => x.Etag).OriginalValue = original;
            ChildSync.Sync(context, existing.Contracts, entity.Contracts, c => c.Id);
            ChildSync.Sync(context, existing.Salaries, entity.Salaries, s => s.Id);
            ChildSync.Sync(context, existing.Families, entity.Families, f => f.Id);
        }

        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
