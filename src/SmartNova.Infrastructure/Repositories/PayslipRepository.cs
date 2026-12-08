namespace SmartNova.Infrastructure.Repositories;

/// <summary>EF Core adapter of <see cref="IPayslipRepository"/>.</summary>
public sealed class PayslipRepository(SmartNovaDbContext context, ICompanyScopeProvider companyScope)
    : IPayslipRepository
{
    private IQueryable<PayslipEntity> Scoped() =>
        context.Payslips.AsNoTracking().Include(x => x.Lines).Where(x => x.CompanyId == companyScope.CurrentCompanyId);

    public async Task<Payslip?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var e = await Scoped().FirstOrDefaultAsync(x => x.Id == id, cancellationToken).ConfigureAwait(false);
        return e?.ToDomain();
    }

    public Task<bool> ExistsAsync(
        Guid employeeId,
        Guid periodId,
        int fortnight,
        CancellationToken cancellationToken = default
    ) =>
        context
            .Payslips.AsNoTracking()
            .AnyAsync(
                x => x.EmployeeId == employeeId && x.PeriodId == periodId && x.Fortnight == fortnight,
                cancellationToken
            );

    public async Task SaveAsync(Payslip payslip, CancellationToken cancellationToken = default)
    {
        var entity = payslip.ToEntity();
        var existing = await context
            .Payslips.Include(x => x.Lines)
            .FirstOrDefaultAsync(x => x.Id == entity.Id, cancellationToken)
            .ConfigureAwait(false);
        if (existing is null)
        {
            entity.Etag = null;
            await context.Payslips.AddAsync(entity, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            // The version the caller loaded must still be the stored one (optimistic concurrency)
            var original = entity.Etag;
            context.Entry(existing).CurrentValues.SetValues(entity);
            context.Entry(existing).Property(x => x.UpdatedAt).IsModified = true; // children may be the only change: the row must still be stamped
            if (original is not null)
                context.Entry(existing).Property(x => x.Etag).OriginalValue = original;
            // The lines are the result of a calculation: replaced as a whole
            context.PayslipLines.RemoveRange(existing.Lines);
            existing.Lines.Clear();
            foreach (var line in entity.Lines)
            {
                existing.Lines.Add(line);
                context.Entry(line).State = EntityState.Added;
            }
        }

        await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        // Read untracked, saved as a fresh copy: nothing stays tracked, so a batch of payslips does not make every save slower than the one before
        var saved = existing ?? entity;
        foreach (var line in saved.Lines)
            context.Entry(line).State = EntityState.Detached;
        context.Entry(saved).State = EntityState.Detached;
    }
}
