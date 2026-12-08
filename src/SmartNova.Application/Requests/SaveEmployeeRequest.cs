namespace SmartNova.Application.Requests;

/// <summary>Creates (no id) or updates an employee with the whole dated history.</summary>
public sealed record SaveEmployeeRequest(
    Guid? Id,
    string? Number,
    string FirstName,
    string LastName,
    string? Email,
    DateTime HireDate,
    IReadOnlyList<ContractRequest> Contracts,
    IReadOnlyList<SalaryRevisionRequest> Salaries,
    IReadOnlyList<FamilySituationRequest> Families,
    string? Etag = null
);
