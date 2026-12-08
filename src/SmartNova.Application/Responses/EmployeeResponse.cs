namespace SmartNova.Application.Responses;

public sealed record EmployeeResponse(
    Guid Id,
    string Number,
    string FirstName,
    string LastName,
    string? Email,
    DateTime HireDate,
    DateTime? TerminationDate,
    EmployeeSituation Situation,
    IReadOnlyList<ContractResponse> Contracts,
    IReadOnlyList<SalaryRevisionResponse> Salaries,
    IReadOnlyList<FamilySituationResponse> Families,
    string? Etag
)
{
    public string FullName => $"{LastName} {FirstName}";
}
