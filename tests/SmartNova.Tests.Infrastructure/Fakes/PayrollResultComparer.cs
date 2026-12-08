namespace SmartNova.Tests.Infrastructure.Fakes;

/// <summary>A record compares its lists by reference: a result is compared by its figures, then by its lines.</summary>
internal sealed class PayrollResultComparer : IEqualityComparer<PayrollResult?>
{
    public bool Equals(PayrollResult? x, PayrollResult? y) =>
        x is not null
        && y is not null
        && x with { Lines = [] } == y with { Lines = [] }
        && x.Lines.SequenceEqual(y.Lines);

    public int GetHashCode(PayrollResult? obj) => obj?.NetSalary.GetHashCode() ?? 0;
}
