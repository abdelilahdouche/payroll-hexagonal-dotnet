namespace SmartNova.Application.UseCases;

public sealed class SaveEmployeeUseCase(IEmployeeRepository employees, ICompanyScopeProvider companyScope)
    : ISaveEmployeeUseCase
{
    public async Task<EmployeeResponse> ExecuteAsync(
        SaveEmployeeRequest c,
        CancellationToken cancellationToken = default
    )
    {
        Employee employee;
        if (c.Id is { } id)
        {
            employee = await employees.GetByIdAsync(id, cancellationToken)
                ?? throw new DomainException("The employee does not exist.");
            if (c.Etag is not null && c.Etag != employee.Etag)
                throw new DomainException(
                    "This employee was modified in the meantime by another user: reload it and start again."
                );
            if (!string.IsNullOrWhiteSpace(c.Number) && c.Number.Trim() != employee.Number)
                throw new DomainException("The employee number cannot be changed.");
            employee.ChangeHireDate(c.HireDate);
        }
        else
        {
            if (string.IsNullOrWhiteSpace(c.Number))
                throw new DomainException("The employee number is required.");
            var number = c.Number.Trim();
            if (await employees.NumberExistsAsync(number, null, cancellationToken))
                throw new DomainException($"The number {number} is already used by another employee.");
            employee = new Employee(companyScope.CurrentCompanyId, number, c.FirstName, c.LastName, c.HireDate);
        }

        employee.Rename(c.FirstName, c.LastName);
        employee.ChangeEmail(c.Email);
        employee.ReplaceContracts(c.Contracts.Select(x => x.ToDomain()));
        employee.ReplaceSalaries(c.Salaries.Select(x => x.ToDomain()));
        employee.ReplaceFamilies(c.Families.Select(x => x.ToDomain()));
        if (employee.Contracts.Count == 0 || employee.Salaries.Count == 0)
            throw new DomainException("An employee needs at least one contract and one salary.");

        await employees.SaveAsync(employee, cancellationToken);
        // Re-read: the Etag (SQL Server rowversion) only exists once the row is written, so the response must come from the database.
        return (await employees.GetByIdAsync(employee.Id, cancellationToken) ?? employee).ToResponse();
    }
}
