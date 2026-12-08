namespace SmartNova.Domain.ValueObjects;

public record BankAccount(
    string BankName,
    string? Agency,
    string AccountNumber,
    string? Iban,
    string? Swift,
    string? Domiciliation
);
