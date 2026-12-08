namespace SmartNova.Infrastructure.EntityConfigurations;

public sealed class EmployeeEntityConfiguration : IEntityTypeConfiguration<EmployeeEntity>
{
    public void Configure(EntityTypeBuilder<EmployeeEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CompanyId).IsRequired();
        builder.Property(x => x.Number).HasMaxLength(50).IsRequired();
        builder.Property(x => x.FirstName).HasMaxLength(Employee.MaxNameLength).IsRequired();
        builder.Property(x => x.LastName).HasMaxLength(Employee.MaxNameLength).IsRequired();
        builder.Property(x => x.Nationality).HasMaxLength(50);
        builder.Property(x => x.NationalId).HasMaxLength(30);
        builder.Property(x => x.CnssNumber).HasMaxLength(30);
        builder.Property(x => x.PprNumber).HasMaxLength(30);
        builder.Property(x => x.TaxId).HasMaxLength(30);
        builder.Property(x => x.ResidencePermit).HasMaxLength(30);
        builder.Property(x => x.AddressJson).HasColumnType("nvarchar(max)");
        builder.Property(x => x.BankAccountJson).HasColumnType("nvarchar(max)");
        builder.Property(x => x.PaymentMethod).HasDefaultValue(1);
        builder.Property(x => x.Phone).HasMaxLength(50);
        builder.Property(x => x.Email).HasMaxLength(254);
        builder.Property(x => x.Department).HasMaxLength(100);
        builder.Property(x => x.JobTitle).HasMaxLength(100);
        builder.Property(x => x.CreatedBy).HasMaxLength(150);
        builder.Property(x => x.UpdatedBy).HasMaxLength(150);
        builder.Property(x => x.Etag).IsRowVersion();
        builder.HasIndex(x => new { x.CompanyId, x.Number }).IsUnique();
        builder.HasIndex(x => new
        {
            x.CompanyId,
            x.LastName,
            x.FirstName,
        });
        builder.HasMany(x => x.Contracts).WithOne().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.Salaries).WithOne().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.Families).WithOne().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Cascade);
    }
}
