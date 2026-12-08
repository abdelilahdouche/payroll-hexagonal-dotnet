namespace SmartNova.Tests.Domain;

public class PayslipTests
{
    [Fact]
    public void A_payslip_is_unique_by_construction_data_and_starts_as_a_draft()
    {
        var payslip = new Payslip(TestData.CompanyId, " BP-000001 ", Guid.NewGuid(), Guid.NewGuid(), 0);

        Assert.Equal("BP-000001", payslip.Number);
        Assert.Equal(PayslipStatus.Draft, payslip.Status);
        Assert.True(payslip.IsEditable);
        Assert.Throws<DomainException>(() => new Payslip(TestData.CompanyId, "", Guid.NewGuid(), Guid.NewGuid(), 0));
        Assert.Throws<DomainException>(() => new Payslip(TestData.CompanyId, "BP-2", Guid.Empty, Guid.NewGuid(), 0));
        Assert.Throws<DomainException>(() =>
            new Payslip(TestData.CompanyId, "BP-3", Guid.NewGuid(), Guid.NewGuid(), 3)
        );
    }

    [Fact]
    public void It_can_only_be_validated_once_calculated_and_is_then_frozen()
    {
        var payslip = TestData.Payslip(Guid.NewGuid(), PayslipStatus.Draft);

        Assert.Throws<DomainException>(() => payslip.Apply(PayslipAction.Validate, TestData.Now));
        payslip.ApplyResult(TestData.Result(), TestData.ProfileId, Guid.NewGuid(), ParameterStatus.Validated);
        payslip.Apply(PayslipAction.Validate, TestData.Now, "user");

        Assert.Equal(PayslipStatus.Validated, payslip.Status);
        Assert.Equal("user", payslip.ValidatedBy);
        Assert.Equal(TestData.Now, payslip.ValidatedAt);
        Assert.Throws<DomainException>(() => payslip.ChangeInputs(PayslipInputs.Empty));
        Assert.Throws<DomainException>(() =>
            payslip.ApplyResult(TestData.Result(), TestData.ProfileId, Guid.NewGuid(), ParameterStatus.Validated)
        );
    }

    [Fact]
    public void A_paid_payslip_goes_back_step_by_step()
    {
        var payslip = TestData.Payslip(Guid.NewGuid(), PayslipStatus.Paid);

        Assert.Throws<DomainException>(() => payslip.Apply(PayslipAction.BackToCalculated, TestData.Now));
        payslip.Apply(PayslipAction.UndoPaid, TestData.Now);
        payslip.Apply(PayslipAction.BackToCalculated, TestData.Now);

        Assert.True(payslip.IsEditable);
        Assert.Null(payslip.ValidatedAt);
    }

    [Fact]
    public void A_negative_net_pay_cannot_be_validated()
    {
        var payslip = TestData.Payslip(Guid.NewGuid(), PayslipStatus.Calculated, net: -10m);

        Assert.Throws<DomainException>(() => payslip.Apply(PayslipAction.Validate, TestData.Now));
    }

    [Fact]
    public void Changing_the_inputs_of_a_calculated_payslip_brings_it_back_to_draft()
    {
        var payslip = TestData.Payslip(Guid.NewGuid(), PayslipStatus.Calculated);

        payslip.ChangeInputs(PayslipInputs.Empty with { UnpaidDays = 1m });

        Assert.Equal(PayslipStatus.Draft, payslip.Status);
    }

    [Fact]
    public void The_inputs_refuse_negative_amounts_and_the_same_earning_twice()
    {
        var earning = Guid.NewGuid();

        Assert.Throws<DomainException>(() => (PayslipInputs.Empty with { Advance = -1m }).EnsureValid());
        Assert.Throws<DomainException>(() =>
            (
                PayslipInputs.Empty with
                {
                    Earnings = [new EarningEntry(earning, 1m), new EarningEntry(earning, 2m)],
                }
            ).EnsureValid()
        );
    }
}
