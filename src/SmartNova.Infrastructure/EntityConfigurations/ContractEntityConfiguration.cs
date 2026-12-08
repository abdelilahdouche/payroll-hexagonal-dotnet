namespace SmartNova.Infrastructure.EntityConfigurations;

public sealed class ContractEntityConfiguration : IEntityTypeConfiguration<ContractEntity>
{
    public void Configure(EntityTypeBuilder<ContractEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Regime).HasMaxLength(50).IsRequired();
        builder.Property(x => x.TerminationReason).HasMaxLength(300);
    }
}
