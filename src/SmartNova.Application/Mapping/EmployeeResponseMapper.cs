namespace SmartNova.Application.Mapping;

/// <summary>Builds the responses from the aggregate: the caller never receives a domain object.</summary>
public static class EmployeeResponseMapper
{
    public static EmployeeResponse ToResponse(this Employee e) =>
        new(
            e.Id,
            e.Number,
            e.FirstName,
            e.LastName,
            e.Email,
            e.HireDate,
            e.TerminationDate,
            e.Situation,
            [
                .. e
                    .Contracts.OrderBy(c => c.StartDate)
                    .Select(c => new ContractResponse(
                        c.Id,
                        c.Type,
                        c.StartDate,
                        c.EndDate,
                        c.ProfileId,
                        c.Frequency,
                        c.Regime,
                        c.HourlyPay
                    )),
            ],
            [
                .. e
                    .Salaries.OrderBy(s => s.EffectiveFrom)
                    .Select(s => new SalaryRevisionResponse(s.Id, s.EffectiveFrom, s.BaseSalary, s.Reason)),
            ],
            [
                .. e
                    .Families.OrderBy(f => f.EffectiveFrom)
                    .Select(f => new FamilySituationResponse(
                        f.Id,
                        f.EffectiveFrom,
                        f.MaritalStatus,
                        f.Children,
                        f.Dependants
                    )),
            ],
            e.Etag
        );
}
