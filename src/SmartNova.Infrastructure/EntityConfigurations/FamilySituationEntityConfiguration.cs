namespace SmartNova.Infrastructure.EntityConfigurations;

public sealed class FamilySituationEntityConfiguration : IEntityTypeConfiguration<FamilySituationEntity>
{
    public void Configure(EntityTypeBuilder<FamilySituationEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.EmployeeId, x.EffectiveFrom }).IsUnique();
    }
}
