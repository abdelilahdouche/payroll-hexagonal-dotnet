using SmartNova.Application.Requests;
using SmartNova.Application.UseCases;

namespace SmartNova.Api.Endpoints;

/// <summary>The employee routes. Endpoints only call a use case through its interface and shape the HTTP answer: no rule lives here.</summary>
public static class EmployeeEndpoints
{
    public static IEndpointRouteBuilder MapEmployeeEndpoints(this IEndpointRouteBuilder api)
    {
        api.MapPost(
            "/employees",
            async (SaveEmployeeRequest request, ISaveEmployeeUseCase service, CancellationToken ct) =>
            {
                var employee = await service.ExecuteAsync(request, ct);
                return Results.Created($"/api/employees/{employee.Id}", employee);
            }
        );

        api.MapGet(
            "/employees",
            async (string? search, bool? activeOnly, IListEmployeesUseCase service, CancellationToken ct) =>
                Results.Ok(await service.ExecuteAsync(new ListEmployeesRequest(search, activeOnly ?? false), ct))
        );

        api.MapGet("/employees/{id:guid}", async (Guid id, IGetEmployeeUseCase service, CancellationToken ct) =>
            await service.ExecuteAsync(new GetEmployeeRequest(id), ct) is { } employee
                ? Results.Ok(employee)
                : Results.NotFound()
        );

        return api;
    }
}
