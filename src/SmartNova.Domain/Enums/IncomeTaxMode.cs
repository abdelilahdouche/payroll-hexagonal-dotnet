namespace SmartNova.Domain.Enums;

public enum IncomeTaxMode
{
    /// <summary>Progressive scale (barème), with professional expenses and family deduction.</summary>
    Progressive = 0,

    /// <summary>Flat-rate withholding on the gross amount (occasional staff).</summary>
    FlatRate = 1,
    Exempt = 2,
}
