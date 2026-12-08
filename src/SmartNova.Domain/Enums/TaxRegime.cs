namespace SmartNova.Domain.Enums;

/// <summary>How an earning enters the base of a tax or contribution.</summary>
public enum TaxRegime
{
    /// <summary>The whole amount is in the base.</summary>
    Taxable = 0,

    /// <summary>Never in the base.</summary>
    Exempt = 1,

    /// <summary>Only the part above the exemption cap is in the base.</summary>
    Partial = 2,
}
