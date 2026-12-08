namespace SmartNova.Domain.Entities;

/// <summary>An employee.</summary>
public sealed class Employee : CompanyScopedAggregateRoot
{
    public const int MaxNameLength = 100;

    private readonly List<Contract> _contracts = [];
    private readonly List<SalaryRevision> _salaries = [];
    private readonly List<FamilySituation> _families = [];

    public string Number { get; private set; } = null!;
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public DateTime? BirthDate { get; private set; }
    public Sex? Sex { get; private set; }
    public string? Nationality { get; private set; }
    public string? NationalId { get; private set; }
    public string? CnssNumber { get; private set; }
    public string? PprNumber { get; private set; }
    public string? TaxId { get; private set; }
    public string? ResidencePermit { get; private set; }
    public Address? Address { get; private set; }
    public string? Phone { get; private set; }
    public string? Email { get; private set; }
    public string? Department { get; private set; }
    public string? JobTitle { get; private set; }
    public BankAccount? BankAccount { get; private set; }

    /// <summary>How the salary is paid; only the transfers go to the bank transfer order.</summary>
    public PaymentMethod PaymentMethod { get; private set; } = PaymentMethod.Transfer;
    public DateTime HireDate { get; private set; }
    public DateTime? TerminationDate { get; private set; }
    public EmployeeSituation Situation { get; private set; }

    /// <summary>SQL Server rowversion (base64), the optimistic concurrency token.</summary>
    public string? Etag { get; private set; }

    public IReadOnlyList<Contract> Contracts => _contracts;
    public IReadOnlyList<SalaryRevision> Salaries => _salaries;
    public IReadOnlyList<FamilySituation> Families => _families;

    public string FullName => $"{LastName} {FirstName}";
    public bool IsActive => TerminationDate is null;

    private Employee() { }

    public Employee(Guid companyId, string number, string firstName, string lastName, DateTime hireDate)
        : base(companyId)
    {
        if (string.IsNullOrWhiteSpace(number))
            throw new DomainException("The employee number is required.");
        Number = number.Trim();
        HireDate = hireDate.Date;
        Situation = EmployeeSituation.Working;
        UpdateIdentity(
            firstName,
            lastName,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null
        );
    }

    /// <summary>Rehydrates an existing employee: history is given as is, no rule is replayed.</summary>
    public static Employee Restore(
        Guid id,
        Guid companyId,
        string number,
        string firstName,
        string lastName,
        DateTime? birthDate,
        Sex? sex,
        string? nationality,
        string? nationalId,
        string? cnssNumber,
        string? pprNumber,
        string? taxId,
        string? residencePermit,
        Address? address,
        string? phone,
        string? email,
        string? department,
        string? jobTitle,
        BankAccount? bankAccount,
        DateTime hireDate,
        DateTime? terminationDate,
        EmployeeSituation situation,
        IEnumerable<Contract> contracts,
        IEnumerable<SalaryRevision> salaries,
        IEnumerable<FamilySituation> families,
        string? etag,
        DateTime createdAt,
        DateTime updatedAt,
        string? createdBy,
        string? updatedBy,
        PaymentMethod paymentMethod = PaymentMethod.Transfer
    )
    {
        var employee = new Employee(id, createdAt, updatedAt, createdBy, updatedBy, companyId)
        {
            Number = number,
            FirstName = firstName,
            LastName = lastName,
            BirthDate = birthDate,
            Sex = sex,
            Nationality = nationality,
            NationalId = nationalId,
            CnssNumber = cnssNumber,
            PprNumber = pprNumber,
            TaxId = taxId,
            ResidencePermit = residencePermit,
            Address = address,
            Phone = phone,
            Email = email,
            Department = department,
            JobTitle = jobTitle,
            BankAccount = bankAccount,
            HireDate = hireDate,
            TerminationDate = terminationDate,
            Situation = situation,
            Etag = etag,
            PaymentMethod = paymentMethod,
        };
        employee._contracts.AddRange(contracts);
        employee._salaries.AddRange(salaries);
        employee._families.AddRange(families);
        return employee;
    }

    private Employee(
        Guid id,
        DateTime createdAt,
        DateTime updatedAt,
        string? createdBy,
        string? updatedBy,
        Guid companyId
    )
        : base(id, companyId, createdAt, updatedAt, createdBy, updatedBy) { }

    /// <summary>Changes the name alone, with the same rules as <see cref="UpdateIdentity"/>.</summary>
    public void Rename(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName) || firstName.Trim().Length > MaxNameLength)
            throw new DomainException($"The first name is required ({MaxNameLength} characters maximum).");
        if (string.IsNullOrWhiteSpace(lastName) || lastName.Trim().Length > MaxNameLength)
            throw new DomainException($"The last name is required ({MaxNameLength} characters maximum).");
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
    }

    /// <summary>Changes the e-mail address alone (blank removes it), (it must contain an @).</summary>
    public void ChangeEmail(string? email)
    {
        var clean = Clean(email);
        if (clean is not null && !clean.Contains('@'))
            throw new DomainException("The e-mail address is invalid.");
        Email = clean;
    }

    public void UpdateIdentity(
        string firstName,
        string lastName,
        DateTime? birthDate,
        Sex? sex,
        string? nationality,
        string? nationalId,
        string? cnssNumber,
        string? pprNumber,
        string? taxId,
        string? residencePermit,
        Address? address,
        string? phone,
        string? email,
        string? department,
        string? jobTitle,
        BankAccount? bankAccount,
        EmployeeSituation? situation
    )
    {
        if (string.IsNullOrWhiteSpace(firstName) || firstName.Trim().Length > MaxNameLength)
            throw new DomainException($"The first name is required ({MaxNameLength} characters maximum).");
        if (string.IsNullOrWhiteSpace(lastName) || lastName.Trim().Length > MaxNameLength)
            throw new DomainException($"The last name is required ({MaxNameLength} characters maximum).");
        if (birthDate is { } birth && birth.Date >= HireDate)
            throw new DomainException("The birth date must be before the hire date.");
        if (sex is { } s && !Enum.IsDefined(s))
            throw new DomainException("The sex is invalid.");
        if (email is { Length: > 0 } && !email.Contains('@'))
            throw new DomainException("The e-mail address is invalid.");

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        BirthDate = birthDate?.Date;
        Sex = sex;
        Nationality = Clean(nationality);
        NationalId = Clean(nationalId)?.ToUpperInvariant();
        CnssNumber = Clean(cnssNumber);
        PprNumber = Clean(pprNumber);
        TaxId = Clean(taxId);
        ResidencePermit = Clean(residencePermit);
        Address = address;
        Phone = Clean(phone);
        Email = Clean(email);
        Department = Clean(department);
        JobTitle = Clean(jobTitle);
        BankAccount = bankAccount;
        if (situation is { } value)
        {
            if (!Enum.IsDefined(value))
                throw new DomainException("The situation is invalid.");
            Situation = value;
        }
    }

    /// <summary>Sets how the salary is paid. A transfer without account is allowed: the transfer order lists it as « RIB manquant » for the officer to fix.</summary>
    public void ChangePaymentMethod(PaymentMethod method)
    {
        if (!Enum.IsDefined(method))
            throw new DomainException("The payment method is invalid.");
        PaymentMethod = method;
    }

    public void ChangeHireDate(DateTime hireDate)
    {
        if (TerminationDate is { } end && hireDate.Date > end.Date)
            throw new DomainException("The hire date cannot be after the termination date.");
        HireDate = hireDate.Date;
    }

    /// <summary>Adds a contract. It cannot overlap another one; a new open contract needs the previous one to end before it starts.</summary>
    public Contract AddContract(
        ContractType type,
        DateTime startDate,
        DateTime? endDate,
        Guid profileId,
        PaymentFrequency frequency,
        string? regime,
        bool hourlyPay = false
    )
    {
        if (!Enum.IsDefined(type) || !Enum.IsDefined(frequency))
            throw new DomainException("The contract type or payment frequency is invalid.");
        if (profileId == Guid.Empty)
            throw new DomainException("The payroll profile is required.");
        if (endDate is { } end && end.Date < startDate.Date)
            throw new DomainException("The contract end date cannot be before its start date.");
        var upper = endDate?.Date ?? DateTime.MaxValue;
        if (_contracts.Any(c => startDate.Date <= (c.EndDate?.Date ?? DateTime.MaxValue) && upper >= c.StartDate.Date))
            throw new DomainException("This contract overlaps another contract of the employee.");

        var contract = new Contract(
            Guid.NewGuid(),
            type,
            startDate.Date,
            endDate?.Date,
            profileId,
            frequency,
            string.IsNullOrWhiteSpace(regime)
                ? Payroll.ProfessionalExpenseRule.DefaultRegime
                : regime.Trim().ToUpperInvariant(),
            null,
            hourlyPay
        );
        _contracts.Add(contract);
        return contract;
    }

    public void ChangeContractProfile(Guid contractId, Guid profileId, string? regime)
    {
        var index = _contracts.FindIndex(c => c.Id == contractId);
        if (index < 0)
            throw new DomainException("The contract does not exist.");
        if (profileId == Guid.Empty)
            throw new DomainException("The payroll profile is required.");
        _contracts[index] = _contracts[index] with
        {
            ProfileId = profileId,
            Regime = string.IsNullOrWhiteSpace(regime)
                ? Payroll.ProfessionalExpenseRule.DefaultRegime
                : regime.Trim().ToUpperInvariant(),
        };
    }

    /// <summary>Ends the employment: closes the open contract on <paramref name="date"/> and marks the employee as outgoing.</summary>
    public void Terminate(DateTime date, string? reason)
    {
        if (TerminationDate is not null)
            throw new DomainException("The employee has already left.");
        if (date.Date < HireDate)
            throw new DomainException("The termination date cannot be before the hire date.");
        var index = _contracts.FindIndex(c => c.EndDate is null);
        if (index >= 0)
        {
            if (date.Date < _contracts[index].StartDate)
                throw new DomainException("The termination date cannot be before the start of the current contract.");
            _contracts[index] = _contracts[index] with { EndDate = date.Date, TerminationReason = Clean(reason) };
        }

        TerminationDate = date.Date;
        Situation = EmployeeSituation.Outgoing;
    }

    /// <summary>Follows a work stoppage (sickness, maternity, work accident) of the employee.</summary>
    public bool FollowStoppage(EmployeeSituation? stoppage)
    {
        var stoppages = new[]
        {
            EmployeeSituation.Maternity,
            EmployeeSituation.Sickness,
            EmployeeSituation.WorkAccident,
        };
        if (Situation != EmployeeSituation.Working && !stoppages.Contains(Situation))
            return false;
        var wanted = stoppage ?? EmployeeSituation.Working;
        if (stoppage is { } s && !stoppages.Contains(s))
            throw new DomainException("The situation is not a work stoppage.");
        if (wanted == Situation)
            return false;
        Situation = wanted;
        return true;
    }

    public SalaryRevision AddSalaryRevision(DateTime effectiveFrom, decimal baseSalary, string? reason)
    {
        if (baseSalary < 0)
            throw new DomainException("The salary cannot be negative.");
        if (_salaries.Any(s => s.EffectiveFrom.Date == effectiveFrom.Date))
            throw new DomainException("A salary revision already exists on this date.");
        var revision = new SalaryRevision(Guid.NewGuid(), effectiveFrom.Date, baseSalary, Clean(reason));
        _salaries.Add(revision);
        return revision;
    }

    public FamilySituation AddFamilySituation(
        DateTime effectiveFrom,
        MaritalStatus maritalStatus,
        int children,
        int dependants
    )
    {
        if (!Enum.IsDefined(maritalStatus))
            throw new DomainException("The marital status is invalid.");
        if (children is < 0 or > 30 || dependants is < 0 or > 30)
            throw new DomainException("The number of children or dependants is invalid.");
        if (_families.Any(f => f.EffectiveFrom.Date == effectiveFrom.Date))
            throw new DomainException("A family situation already exists on this date.");
        var situation = new FamilySituation(Guid.NewGuid(), effectiveFrom.Date, maritalStatus, children, dependants);
        _families.Add(situation);
        return situation;
    }

    /// <summary>Replaces the contracts (an empty id is a new one). They are valid, do not overlap, and at most one has no end date.</summary>
    public void ReplaceContracts(IEnumerable<Contract> contracts)
    {
        var list = contracts
            .Select(c =>
                c with
                {
                    Id = c.Id == Guid.Empty ? Guid.NewGuid() : c.Id,
                    StartDate = c.StartDate.Date,
                    EndDate = c.EndDate?.Date,
                    Regime = string.IsNullOrWhiteSpace(c.Regime)
                        ? Payroll.ProfessionalExpenseRule.DefaultRegime
                        : c.Regime.Trim().ToUpperInvariant(),
                }
            )
            .OrderBy(c => c.StartDate)
            .ToList();
        foreach (var c in list)
        {
            if (!Enum.IsDefined(c.Type) || !Enum.IsDefined(c.Frequency))
                throw new DomainException("The contract type or payment frequency is invalid.");
            if (c.ProfileId == Guid.Empty)
                throw new DomainException("The payroll profile is required.");
            if (c.EndDate is { } end && end < c.StartDate)
                throw new DomainException("The contract end date cannot be before its start date.");
        }

        for (var i = 1; i < list.Count; i++)
        {
            if (list[i - 1].EndDate is not { } previousEnd || list[i].StartDate <= previousEnd)
                throw new DomainException("Contracts of an employee cannot overlap.");
        }

        _contracts.Clear();
        _contracts.AddRange(list);
    }

    /// <summary>Replaces the salary history (an empty id is a new one). One revision per date, no negative salary.</summary>
    public void ReplaceSalaries(IEnumerable<SalaryRevision> salaries)
    {
        var list = salaries
            .Select(s =>
                s with
                {
                    Id = s.Id == Guid.Empty ? Guid.NewGuid() : s.Id,
                    EffectiveFrom = s.EffectiveFrom.Date,
                    Reason = Clean(s.Reason),
                }
            )
            .ToList();
        if (list.Any(s => s.BaseSalary < 0))
            throw new DomainException("The salary cannot be negative.");
        if (list.GroupBy(s => s.EffectiveFrom).Any(g => g.Count() > 1))
            throw new DomainException("Two salary revisions have the same date.");
        _salaries.Clear();
        _salaries.AddRange(list);
    }

    /// <summary>Replaces the family situations (an empty id is a new one). One per date.</summary>
    public void ReplaceFamilies(IEnumerable<FamilySituation> families)
    {
        var list = families
            .Select(f =>
                f with
                {
                    Id = f.Id == Guid.Empty ? Guid.NewGuid() : f.Id,
                    EffectiveFrom = f.EffectiveFrom.Date,
                }
            )
            .ToList();
        if (list.Any(f => !Enum.IsDefined(f.MaritalStatus) || f.Children is < 0 or > 30 || f.Dependants is < 0 or > 30))
            throw new DomainException("The marital status, the number of children or of dependants is invalid.");
        if (list.GroupBy(f => f.EffectiveFrom).Any(g => g.Count() > 1))
            throw new DomainException("Two family situations have the same date.");
        _families.Clear();
        _families.AddRange(list);
    }

    /// <summary>The contract in force on <paramref name="day"/>, null when there is none.</summary>
    public Contract? ContractOn(DateTime day) =>
        _contracts.Where(c => c.CoversDay(day)).OrderByDescending(c => c.StartDate).FirstOrDefault();

    /// <summary>The base salary in force on <paramref name="day"/> (latest revision started by then), null when the first one starts later.</summary>
    public SalaryRevision? SalaryOn(DateTime day) =>
        _salaries.Where(s => s.EffectiveFrom.Date <= day.Date).OrderByDescending(s => s.EffectiveFrom).FirstOrDefault();

    public FamilySituation? FamilyOn(DateTime day) =>
        _families.Where(f => f.EffectiveFrom.Date <= day.Date).OrderByDescending(f => f.EffectiveFrom).FirstOrDefault();

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
