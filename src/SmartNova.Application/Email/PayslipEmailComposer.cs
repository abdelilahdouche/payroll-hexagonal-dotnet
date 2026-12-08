using System.Globalization;

namespace SmartNova.Application.Email;

/// <summary>The default wording of the payslip e-mail (French, net pay in DH).</summary>
public sealed class PayslipEmailComposer : IPayslipEmailComposer
{
    private static readonly CultureInfo French = CultureInfo.GetCultureInfo("fr-FR");

    public EmailMessage Compose(Payslip payslip, Employee employee)
    {
        ArgumentNullException.ThrowIfNull(payslip);
        ArgumentNullException.ThrowIfNull(employee);
        if (payslip.Result is null)
            throw new DomainException("The payslip has no result to announce.");
        if (string.IsNullOrWhiteSpace(employee.Email))
            throw new DomainException($"{employee.FullName} has no e-mail address.");

        return new EmailMessage(
            employee.Email,
            employee.FullName,
            $"Votre bulletin de paie {payslip.Number}",
            $"Bonjour {employee.FirstName},\n\nVotre bulletin {payslip.Number} est disponible. Net à payer : {payslip.Result.NetSalary.ToString("N2", French)} DH.\n\nCordialement,\nLe service paie"
        );
    }
}
