namespace SmartNova.Infrastructure.Models;

/// <summary>A payslip: the typed inputs as JSON, the totals as columns (lists and statements read them without rebuilding anything), the lines in their own table.</summary>
public sealed class PayslipEntity : IAuditedEntity
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Number { get; set; } = null!;
    public Guid EmployeeId { get; set; }
    public Guid PeriodId { get; set; }
    public Guid? ProfileId { get; set; }
    public int Fortnight { get; set; }
    public int Status { get; set; }
    public string InputsJson { get; set; } = null!;
    public Guid? LegalParametersId { get; set; }
    public int? LegalParametersStatus { get; set; }
    public DateTime? ValidatedAt { get; set; }
    public string? ValidatedBy { get; set; }
    public decimal LoanDeduction { get; set; }
    public bool HasResult { get; set; }
    public decimal PaidDays { get; set; }
    public decimal BaseSalary { get; set; }
    public decimal OvertimeAmount { get; set; }
    public decimal SeniorityAmount { get; set; }
    public decimal EarningsAmount { get; set; }
    public decimal GrossSalary { get; set; }
    public decimal CnssBase { get; set; }
    public decimal CnssCeilinged { get; set; }
    public decimal CnssEmployee { get; set; }
    public decimal AmoEmployee { get; set; }
    public decimal TaxableGross { get; set; }
    public decimal ProfessionalExpenses { get; set; }
    public decimal ExpenseBase { get; set; }
    public decimal NetTaxable { get; set; }
    public decimal IncomeTax { get; set; }
    public decimal Css { get; set; }
    public decimal FundsEmployee { get; set; }
    public decimal Advance { get; set; }
    public decimal NetBeforeRounding { get; set; }
    public decimal Rounding { get; set; }
    public decimal NetSalary { get; set; }
    public decimal EmployerContributions { get; set; }
    public decimal TotalDeductions { get; set; }
    public string? SnapshotJson { get; set; }

    /// <summary>SQL Server rowversion, used as optimistic concurrency token.</summary>
    public byte[]? Etag { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
    public List<PayslipLineEntity> Lines { get; set; } = [];
}
