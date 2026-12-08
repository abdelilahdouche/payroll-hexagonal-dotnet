namespace SmartNova.Domain.Enums;

/// <summary>Kinds of employment contract. The legal treatment of each one is data (<see cref="Payroll.ContractRule"/>). Persisted as int: never renumber.</summary>
public enum ContractType
{
    Permanent = 1,
    Intern = 2,
    Occasional = 3,
    Exempt = 4,
    AnapecI = 5,
    AnapecII = 6,
    AnapecIII = 7,
    Tahfiz = 8,
    Idmaj = 9,
    IncomeTaxExempt = 10,
    TemporaryTeacher = 11,
    PhdStudent = 12,
}
