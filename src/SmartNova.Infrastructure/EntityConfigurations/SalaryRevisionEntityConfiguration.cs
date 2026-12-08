namespace SmartNova.Infrastructure.EntityConfigurations;

public sealed class SalaryRevisionEntityConfiguration : IEntityTypeConfiguration<SalaryRevisionEntity>
{
    public void Configure(EntityTypeBuilder<SalaryRevisionEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.BaseSalary).HasColumnType("decimal(18,2)");
        builder.Property(x => x.Reason).HasMaxLength(300);
        builder.HasIndex(x => new { x.EmployeeId, x.EffectiveFrom }).IsUnique();
    }
}
