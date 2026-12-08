namespace SmartNova.Domain.Enums;

/// <summary>Situation of an employee towards the CNSS declaration (DAMANCOM codes). Persisted as int: never renumber.</summary>
public enum EmployeeSituation
{
    Incoming = 1,
    Outgoing = 2,
    Deceased = 3,
    Maternity = 4,
    Sickness = 5,
    WorkAccident = 6,
    OccupationalDisease = 7,
    Other = 8,
    Working = 9,
    MaintainedWithoutPay = 10,
}
