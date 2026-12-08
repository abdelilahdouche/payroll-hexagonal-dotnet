namespace SmartNova.Application.Mapping;

/// <summary>Turns the request items into domain value objects: the domain never sees a Request.</summary>
public static class EmployeeRequestMapper
{
    public static Contract ToDomain(this ContractRequest c) =>
        new(
            c.Id,
            c.Type,
            c.StartDate,
            c.EndDate,
            c.ProfileId,
            c.Frequency,
            c.Regime ?? string.Empty,
            null,
            c.HourlyPay
        );

    public static SalaryRevision ToDomain(this SalaryRevisionRequest s) =>
        new(s.Id, s.EffectiveFrom, s.BaseSalary, s.Reason);

    public static FamilySituation ToDomain(this FamilySituationRequest f) =>
        new(f.Id, f.EffectiveFrom, f.MaritalStatus, f.Children, f.Dependants);
}
