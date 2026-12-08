namespace SmartNova.Infrastructure.Mapping;

/// <summary>Employee ⇄ EmployeeEntity: the dated history goes to the child tables, the value objects to JSON columns.</summary>
internal static class EmployeeMapper
{
    public static Employee ToDomain(this EmployeeEntity e) =>
        Employee.Restore(
            e.Id,
            e.CompanyId,
            e.Number,
            e.FirstName,
            e.LastName,
            e.BirthDate,
            (Sex?)e.Sex,
            e.Nationality,
            e.NationalId,
            e.CnssNumber,
            e.PprNumber,
            e.TaxId,
            e.ResidencePermit,
            EntityJson.From<Address>(e.AddressJson),
            e.Phone,
            e.Email,
            e.Department,
            e.JobTitle,
            EntityJson.From<BankAccount>(e.BankAccountJson),
            e.HireDate,
            e.TerminationDate,
            (EmployeeSituation)e.Situation,
            e.Contracts.Select(c => new Contract(
                c.Id,
                (ContractType)c.Type,
                c.StartDate,
                c.EndDate,
                c.ProfileId,
                (PaymentFrequency)c.Frequency,
                c.Regime,
                c.TerminationReason,
                c.HourlyPay
            )),
            e.Salaries.Select(s => new SalaryRevision(s.Id, s.EffectiveFrom, s.BaseSalary, s.Reason)),
            e.Families.Select(f => new FamilySituation(
                f.Id,
                f.EffectiveFrom,
                (MaritalStatus)f.MaritalStatus,
                f.Children,
                f.Dependants
            )),
            e.Etag is null ? null : Convert.ToBase64String(e.Etag),
            e.CreatedAt,
            e.UpdatedAt,
            e.CreatedBy,
            e.UpdatedBy,
            (PaymentMethod)e.PaymentMethod
        );

    public static EmployeeEntity ToEntity(this Employee d) =>
        new()
        {
            Id = d.Id,
            CompanyId = d.CompanyId,
            Number = d.Number,
            FirstName = d.FirstName,
            LastName = d.LastName,
            BirthDate = d.BirthDate,
            Sex = (int?)d.Sex,
            Nationality = d.Nationality,
            NationalId = d.NationalId,
            CnssNumber = d.CnssNumber,
            PprNumber = d.PprNumber,
            TaxId = d.TaxId,
            ResidencePermit = d.ResidencePermit,
            AddressJson = EntityJson.To(d.Address),
            Phone = d.Phone,
            Email = d.Email,
            Department = d.Department,
            JobTitle = d.JobTitle,
            BankAccountJson = EntityJson.To(d.BankAccount),
            PaymentMethod = (int)d.PaymentMethod,
            HireDate = d.HireDate,
            TerminationDate = d.TerminationDate,
            Situation = (int)d.Situation,
            Etag = d.Etag is null ? null : Convert.FromBase64String(d.Etag),
            CreatedAt = d.CreatedAt,
            UpdatedAt = d.UpdatedAt,
            CreatedBy = d.CreatedBy,
            UpdatedBy = d.UpdatedBy,
            Contracts =
            [
                .. d.Contracts.Select(c => new ContractEntity
                {
                    Id = c.Id,
                    EmployeeId = d.Id,
                    Type = (int)c.Type,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    ProfileId = c.ProfileId,
                    Frequency = (int)c.Frequency,
                    Regime = c.Regime,
                    TerminationReason = c.TerminationReason,
                    HourlyPay = c.HourlyPay,
                }),
            ],
            Salaries =
            [
                .. d.Salaries.Select(s => new SalaryRevisionEntity
                {
                    Id = s.Id,
                    EmployeeId = d.Id,
                    EffectiveFrom = s.EffectiveFrom,
                    BaseSalary = s.BaseSalary,
                    Reason = s.Reason,
                }),
            ],
            Families =
            [
                .. d.Families.Select(f => new FamilySituationEntity
                {
                    Id = f.Id,
                    EmployeeId = d.Id,
                    EffectiveFrom = f.EffectiveFrom,
                    MaritalStatus = (int)f.MaritalStatus,
                    Children = f.Children,
                    Dependants = f.Dependants,
                }),
            ],
        };
}
