namespace SmartNova.Infrastructure.Mapping;

/// <summary>Payslip ⇄ PayslipEntity: totals as columns, lines as a table, typed inputs and snapshot as JSON.</summary>
internal static class PayslipMapper
{
    public static Payslip ToDomain(this PayslipEntity e)
    {
        var result = e.HasResult
            ? new PayrollResult(
                e.PaidDays,
                e.BaseSalary,
                e.OvertimeAmount,
                e.SeniorityAmount,
                e.EarningsAmount,
                e.GrossSalary,
                e.CnssBase,
                e.CnssCeilinged,
                e.CnssEmployee,
                e.AmoEmployee,
                e.TaxableGross,
                e.ProfessionalExpenses,
                e.NetTaxable,
                e.IncomeTax,
                e.Css,
                e.FundsEmployee,
                e.Advance,
                e.NetBeforeRounding,
                e.Rounding,
                e.NetSalary,
                e.EmployerContributions,
                e.TotalDeductions,
                [
                    .. e
                        .Lines.OrderBy(l => l.Order)
                        .Select(l => new PayrollLine(
                            l.Code,
                            l.Label,
                            (LineCategory)l.Category,
                            l.Base,
                            l.Rate,
                            l.EmployeeAmount,
                            l.EmployerAmount,
                            l.TaxableForIncomeTax,
                            l.TaxableForCnss
                        )),
                ],
                EntityJson.From<PayrollSnapshot>(e.SnapshotJson)
                    ?? throw new InvalidOperationException("The payslip snapshot is missing."),
                e.ExpenseBase
            )
            : null;
        return Payslip.Restore(
            e.Id,
            e.CompanyId,
            e.Number,
            e.EmployeeId,
            e.PeriodId,
            e.ProfileId,
            e.Fortnight,
            (PayslipStatus)e.Status,
            EntityJson.From<PayslipInputs>(e.InputsJson) ?? PayslipInputs.Empty,
            result,
            e.LegalParametersId,
            (ParameterStatus?)e.LegalParametersStatus,
            e.ValidatedAt,
            e.ValidatedBy,
            e.LoanDeduction,
            e.Etag is null ? null : Convert.ToBase64String(e.Etag),
            e.CreatedAt,
            e.UpdatedAt,
            e.CreatedBy,
            e.UpdatedBy
        );
    }

    public static PayslipEntity ToEntity(this Payslip d)
    {
        var r = d.Result;
        var entity = new PayslipEntity
        {
            Id = d.Id,
            CompanyId = d.CompanyId,
            Number = d.Number,
            EmployeeId = d.EmployeeId,
            PeriodId = d.PeriodId,
            ProfileId = d.ProfileId,
            Fortnight = d.Fortnight,
            Status = (int)d.Status,
            InputsJson = EntityJson.To(d.Inputs)!,
            LegalParametersId = d.LegalParametersId,
            LegalParametersStatus = (int?)d.LegalParametersStatus,
            ValidatedAt = d.ValidatedAt,
            ValidatedBy = d.ValidatedBy,
            Etag = d.Etag is null ? null : Convert.FromBase64String(d.Etag),
            CreatedAt = d.CreatedAt,
            UpdatedAt = d.UpdatedAt,
            CreatedBy = d.CreatedBy,
            UpdatedBy = d.UpdatedBy,
            LoanDeduction = d.LoanDeduction,
            HasResult = r is not null,
        };
        if (r is null)
            return entity;

        entity.PaidDays = r.PaidDays;
        entity.BaseSalary = r.BaseSalary;
        entity.OvertimeAmount = r.OvertimeAmount;
        entity.SeniorityAmount = r.SeniorityAmount;
        entity.EarningsAmount = r.EarningsAmount;
        entity.GrossSalary = r.GrossSalary;
        entity.CnssBase = r.CnssBase;
        entity.CnssCeilinged = r.CnssCeilinged;
        entity.CnssEmployee = r.CnssEmployee;
        entity.AmoEmployee = r.AmoEmployee;
        entity.TaxableGross = r.TaxableGross;
        entity.ProfessionalExpenses = r.ProfessionalExpenses;
        entity.ExpenseBase = r.ExpenseBase;
        entity.NetTaxable = r.NetTaxable;
        entity.IncomeTax = r.IncomeTax;
        entity.Css = r.Css;
        entity.FundsEmployee = r.FundsEmployee;
        entity.Advance = r.Advance;
        entity.NetBeforeRounding = r.NetBeforeRounding;
        entity.Rounding = r.Rounding;
        entity.NetSalary = r.NetSalary;
        entity.EmployerContributions = r.EmployerContributions;
        entity.TotalDeductions = r.TotalDeductions;
        entity.SnapshotJson = EntityJson.To(r.Snapshot);
        var order = 0;
        entity.Lines =
        [
            .. r.Lines.Select(l => new PayslipLineEntity
            {
                Id = Guid.NewGuid(),
                PayslipId = d.Id,
                Order = order++,
                Code = l.Code,
                Label = l.Label,
                Category = (int)l.Category,
                Base = l.Base,
                Rate = l.Rate,
                EmployeeAmount = l.EmployeeAmount,
                EmployerAmount = l.EmployerAmount,
                TaxableForIncomeTax = l.TaxableForIncomeTax,
                TaxableForCnss = l.TaxableForCnss,
            }),
        ];
        return entity;
    }
}
