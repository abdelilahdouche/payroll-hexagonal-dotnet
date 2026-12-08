namespace SmartNova.Tests.Infrastructure.Fakes;

/// <summary>A clock the test moves by hand: audit dates and validation dates become predictable.</summary>
internal sealed class FixedTimeProvider(DateTime utcNow) : TimeProvider
{
    private DateTime _now = DateTime.SpecifyKind(utcNow, DateTimeKind.Utc);

    public void Advance(TimeSpan duration) => _now += duration;

    public override DateTimeOffset GetUtcNow() => new(_now);
}
