namespace SmartNova.Domain.ValueObjects;

public record Address(
    Guid Id,
    string Label,
    string Line1,
    string? Line2,
    string City,
    string? ZipCode,
    string Country,
    AddressType Type,
    // The municipality (commune) of the catalogue: its code goes into the income tax e-declaration. Null on an address saved before it existed.
    Guid? MunicipalityId = null
);
