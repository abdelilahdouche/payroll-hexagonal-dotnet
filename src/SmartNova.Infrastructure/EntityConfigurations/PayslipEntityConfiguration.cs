namespace SmartNova.Infrastructure.EntityConfigurations;

public sealed class PayslipEntityConfiguration : IEntityTypeConfiguration<PayslipEntity>
{
    public void Configure(EntityTypeBuilder<PayslipEntity> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CompanyId).IsRequired();
        builder.Property(x => x.Number).HasMaxLength(50).IsRequired();
        builder.Property(x => x.InputsJson).HasColumnType("nvarchar(max)").IsRequired();
        builder.Property(x => x.SnapshotJson).HasColumnType("nvarchar(max)");
        builder.Property(x => x.ValidatedBy).HasMaxLength(150);
        builder.Property(x => x.CreatedBy).HasMaxLength(150);
        builder.Property(x => x.UpdatedBy).HasMaxLength(150);
        builder.Property(x => x.Etag).IsRowVersion();
        foreach (
            var money in new[]
            {
                nameof(PayslipEntity.BaseSalary),
                nameof(PayslipEntity.OvertimeAmount),
                nameof(PayslipEntity.SeniorityAmount),
                nameof(PayslipEntity.EarningsAmount),
                nameof(PayslipEntity.GrossSalary),
                nameof(PayslipEntity.CnssBase),
                nameof(PayslipEntity.CnssCeilinged),
                nameof(PayslipEntity.CnssEmployee),
                nameof(PayslipEntity.AmoEmployee),
                nameof(PayslipEntity.TaxableGross),
                nameof(PayslipEntity.ProfessionalExpenses),
                nameof(PayslipEntity.ExpenseBase),
                nameof(PayslipEntity.NetTaxable),
                nameof(PayslipEntity.IncomeTax),
                nameof(PayslipEntity.Css),
                nameof(PayslipEntity.FundsEmployee),
                nameof(PayslipEntity.Advance),
                nameof(PayslipEntity.NetBeforeRounding),
                nameof(PayslipEntity.Rounding),
                nameof(PayslipEntity.NetSalary),
                nameof(PayslipEntity.EmployerContributions),
                nameof(PayslipEntity.TotalDeductions),
            }
        )
            builder.Property(money).HasColumnType("decimal(18,2)");
        builder.Property(x => x.LoanDeduction).HasColumnType("decimal(18,2)");
        builder.Property(x => x.PaidDays).HasColumnType("decimal(9,2)");

        // One payslip per employee, period and fortnight; a number is unique in the company
        builder
            .HasIndex(x => new
            {
                x.EmployeeId,
                x.PeriodId,
                x.Fortnight,
            })
            .IsUnique();
        builder.HasIndex(x => new { x.CompanyId, x.Number }).IsUnique();
        builder.HasIndex(x => x.PeriodId);
        // Payroll records are kept: an employee with payslips cannot be deleted
        builder.HasOne<EmployeeEntity>().WithMany().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Lines).WithOne().HasForeignKey(x => x.PayslipId).OnDelete(DeleteBehavior.Cascade);
    }
}
