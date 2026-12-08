namespace SmartNova.Infrastructure;

public sealed class SmartNovaDbContext : DbContext
{
    private readonly ICompanyScopeProvider? _companyScope;
    private readonly TimeProvider _clock;
    private bool HasCompanyScope => _companyScope is not null;
    private Guid ActiveCompanyId => _companyScope?.CurrentCompanyId ?? Guid.Empty;

    public SmartNovaDbContext(
        DbContextOptions<SmartNovaDbContext> options,
        ICompanyScopeProvider? companyScope = null,
        TimeProvider? clock = null
    )
        : base(options)
    {
        _companyScope = companyScope;
        _clock = clock ?? TimeProvider.System;
    }

    public DbSet<EmployeeEntity> Employees => Set<EmployeeEntity>();
    public DbSet<ContractEntity> Contracts => Set<ContractEntity>();
    public DbSet<SalaryRevisionEntity> SalaryRevisions => Set<SalaryRevisionEntity>();
    public DbSet<FamilySituationEntity> FamilySituations => Set<FamilySituationEntity>();
    public DbSet<PayslipEntity> Payslips => Set<PayslipEntity>();
    public DbSet<PayslipLineEntity> PayslipLines => Set<PayslipLineEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new EmployeeEntityConfiguration());
        modelBuilder.ApplyConfiguration(new ContractEntityConfiguration());
        modelBuilder.ApplyConfiguration(new SalaryRevisionEntityConfiguration());
        modelBuilder.ApplyConfiguration(new FamilySituationEntityConfiguration());
        modelBuilder.ApplyConfiguration(new PayslipEntityConfiguration());
        modelBuilder.ApplyConfiguration(new PayslipLineEntityConfiguration());

        // The company is applied to every query, even a read by id: nobody has to remember a Where(CompanyId == ...)
        modelBuilder.Entity<EmployeeEntity>().HasQueryFilter(x => !HasCompanyScope || x.CompanyId == ActiveCompanyId);
        modelBuilder.Entity<PayslipEntity>().HasQueryFilter(x => !HasCompanyScope || x.CompanyId == ActiveCompanyId);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        StampAudit();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default
    )
    {
        StampAudit();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    /// <summary>The audit columns come from the injected clock and the current user, never from the domain.</summary>
    private void StampAudit()
    {
        var now = _clock.GetUtcNow().UtcDateTime;
        var user = _companyScope?.CurrentUserId;
        foreach (var entry in ChangeTracker.Entries<IAuditedEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.CreatedBy = user;
            }

            if (entry.State is EntityState.Added or EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
                entry.Entity.UpdatedBy = user;
            }
        }
    }
}
