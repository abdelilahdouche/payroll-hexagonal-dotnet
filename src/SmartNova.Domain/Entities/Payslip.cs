using SmartNova.Domain.Payroll;

namespace SmartNova.Domain.Entities;

/// <summary>The payslip of an employee for a period (and fortnight).</summary>
public sealed class Payslip : CompanyScopedAggregateRoot
{
    public string Number { get; private set; } = null!;
    public Guid EmployeeId { get; private set; }
    public Guid PeriodId { get; private set; }
    public Guid? ProfileId { get; private set; }
    public int Fortnight { get; private set; }
    public PayslipStatus Status { get; private set; }
    public PayslipInputs Inputs { get; private set; } = PayslipInputs.Empty;
    public PayrollResult? Result { get; private set; }
    public Guid? LegalParametersId { get; private set; }
    public ParameterStatus? LegalParametersStatus { get; private set; }

    /// <summary>The instalments of automatic loans and advances included in the advance of the result (recorded as repayments at validation).</summary>
    public decimal LoanDeduction { get; private set; }
    public DateTime? ValidatedAt { get; private set; }
    public string? ValidatedBy { get; private set; }

    /// <summary>SQL Server rowversion (base64), the optimistic concurrency token.</summary>
    public string? Etag { get; private set; }

    public bool IsEditable => Status is PayslipStatus.Draft or PayslipStatus.Calculated;

    private Payslip() { }

    public Payslip(
        Guid companyId,
        string number,
        Guid employeeId,
        Guid periodId,
        int fortnight,
        PayslipInputs? inputs = null
    )
        : base(companyId)
    {
        if (string.IsNullOrWhiteSpace(number))
            throw new DomainException("The payslip number is required.");
        if (employeeId == Guid.Empty || periodId == Guid.Empty)
            throw new DomainException("The employee and the period are required.");
        if (fortnight is < 0 or > 2)
            throw new DomainException("The fortnight must be 0 (monthly), 1 or 2.");
        Number = number.Trim();
        EmployeeId = employeeId;
        PeriodId = periodId;
        Fortnight = fortnight;
        Status = PayslipStatus.Draft;
        Inputs = inputs ?? PayslipInputs.Empty;
        Inputs.EnsureValid();
    }

    public static Payslip Restore(
        Guid id,
        Guid companyId,
        string number,
        Guid employeeId,
        Guid periodId,
        Guid? profileId,
        int fortnight,
        PayslipStatus status,
        PayslipInputs inputs,
        PayrollResult? result,
        Guid? legalParametersId,
        ParameterStatus? legalParametersStatus,
        DateTime? validatedAt,
        string? validatedBy,
        decimal loanDeduction,
        string? etag,
        DateTime createdAt,
        DateTime updatedAt,
        string? createdBy,
        string? updatedBy
    ) =>
        new(id, createdAt, updatedAt, createdBy, updatedBy, companyId)
        {
            Number = number,
            EmployeeId = employeeId,
            PeriodId = periodId,
            ProfileId = profileId,
            Fortnight = fortnight,
            Status = status,
            Inputs = inputs,
            Result = result,
            LegalParametersId = legalParametersId,
            LegalParametersStatus = legalParametersStatus,
            ValidatedAt = validatedAt,
            ValidatedBy = validatedBy,
            LoanDeduction = loanDeduction,
            Etag = etag,
        };

    private Payslip(
        Guid id,
        DateTime createdAt,
        DateTime updatedAt,
        string? createdBy,
        string? updatedBy,
        Guid companyId
    )
        : base(id, companyId, createdAt, updatedAt, createdBy, updatedBy) { }

    public void ChangeInputs(PayslipInputs inputs)
    {
        EnsureEditable();
        ArgumentNullException.ThrowIfNull(inputs);
        inputs.EnsureValid();
        Inputs = inputs;
        // The figures no longer match what was typed
        Status = PayslipStatus.Draft;
    }

    public void SetLoanDeduction(decimal amount)
    {
        EnsureEditable();
        LoanDeduction = amount;
    }

    /// <summary>Stores the outcome of a calculation with the legal parameters it used.</summary>
    public void ApplyResult(PayrollResult result, Guid profileId, Guid legalParametersId, ParameterStatus legalStatus)
    {
        EnsureEditable();
        ArgumentNullException.ThrowIfNull(result);
        Result = result;
        ProfileId = profileId;
        LegalParametersId = legalParametersId;
        LegalParametersStatus = legalStatus;
        Status = PayslipStatus.Calculated;
    }

    public void Apply(PayslipAction action, DateTime now, string? userId = null)
    {
        switch (action)
        {
            case PayslipAction.Validate:
                if (Status != PayslipStatus.Calculated)
                    throw new DomainException("Only a calculated payslip can be validated.");
                if (Result is null)
                    throw new DomainException("The payslip has no result to validate.");
                if (Result.NetSalary < 0m)
                    throw new DomainException(
                        "The net pay is negative: the deductions exceed the salary. Correct the advance, the absences or the deductions before validating."
                    );
                Status = PayslipStatus.Validated;
                ValidatedAt = now;
                ValidatedBy = userId;
                break;
            case PayslipAction.BackToCalculated:
                if (Status != PayslipStatus.Validated)
                    throw new DomainException("Only a validated payslip can go back to calculated.");
                Status = PayslipStatus.Calculated;
                ValidatedAt = null;
                ValidatedBy = null;
                break;
            case PayslipAction.MarkPaid:
                if (Status != PayslipStatus.Validated)
                    throw new DomainException("Only a validated payslip can be marked as paid.");
                Status = PayslipStatus.Paid;
                break;
            case PayslipAction.UndoPaid:
                if (Status != PayslipStatus.Paid)
                    throw new DomainException("The payslip is not paid.");
                Status = PayslipStatus.Validated;
                break;
            default:
                throw new DomainException("The action is invalid.");
        }
    }

    public void EnsureEditable()
    {
        if (!IsEditable)
            throw new DomainException("A validated payslip cannot be changed: bring it back to calculated first.");
    }
}
