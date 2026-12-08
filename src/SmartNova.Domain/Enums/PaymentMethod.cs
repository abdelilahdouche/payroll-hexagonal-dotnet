namespace SmartNova.Domain.Enums;

/// <summary>How an employee is paid: only the transfers go to the bank transfer order; the tax e-declaration (état 9421) asks for the mode (ES, SIR, CH).</summary>
public enum PaymentMethod
{
    /// <summary>Espèces (ES).</summary>
    Cash = 0,

    /// <summary>Virement (SIR).</summary>
    Transfer = 1,

    /// <summary>Chèque (CH).</summary>
    Cheque = 2,
}
