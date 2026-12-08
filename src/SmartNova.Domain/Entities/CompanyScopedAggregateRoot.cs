namespace SmartNova.Domain.Entities;

public abstract class CompanyScopedAggregateRoot : AggregateRoot
{
    public Guid CompanyId { get; protected set; }

    protected CompanyScopedAggregateRoot() { }

    /// <summary>Rehydrates an existing item (keeps its identity and audit).</summary>
    protected CompanyScopedAggregateRoot(
        Guid id,
        Guid companyId,
        DateTime createdAt,
        DateTime updatedAt,
        string? createdBy,
        string? updatedBy
    )
        : base(id, createdAt, updatedAt, createdBy, updatedBy)
    {
        CompanyId = companyId;
    }

    protected CompanyScopedAggregateRoot(Guid companyId)
    {
        if (companyId == Guid.Empty)
        {
            throw new DomainException("CompanyId is required.");
        }

        CompanyId = companyId;
    }
}
