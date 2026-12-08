namespace SmartNova.Infrastructure.Models;

public sealed class EmployeeEntity : IAuditedEntity
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Number { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime? BirthDate { get; set; }
    public int? Sex { get; set; }
    public string? Nationality { get; set; }
    public string? NationalId { get; set; }
    public string? CnssNumber { get; set; }
    public string? PprNumber { get; set; }
    public string? TaxId { get; set; }
    public string? ResidencePermit { get; set; }
    public string? AddressJson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Department { get; set; }
    public string? JobTitle { get; set; }
    public string? BankAccountJson { get; set; }
    public int PaymentMethod { get; set; } = 1;
    public DateTime HireDate { get; set; }
    public DateTime? TerminationDate { get; set; }
    public int Situation { get; set; }

    /// <summary>SQL Server rowversion, used as optimistic concurrency token.</summary>
    public byte[]? Etag { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
    public List<ContractEntity> Contracts { get; set; } = [];
    public List<SalaryRevisionEntity> Salaries { get; set; } = [];
    public List<FamilySituationEntity> Families { get; set; } = [];
}
