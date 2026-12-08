namespace SmartNova.Infrastructure.EntityConfigurations;

public sealed class PayslipLineEntityConfiguration : IEntityTypeConfiguration<PayslipLineEntity>
{
    public void Configure(EntityTypeBuilder<PayslipLineEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(60).IsRequired();
        builder.Property(x => x.Label).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Base).HasColumnType("decimal(18,2)");
        builder.Property(x => x.Rate).HasColumnType("decimal(9,4)");
        builder.Property(x => x.EmployeeAmount).HasColumnType("decimal(18,2)");
        builder.Property(x => x.EmployerAmount).HasColumnType("decimal(18,2)");
        builder.HasIndex(x => new { x.PayslipId, x.Order });
    }
}
