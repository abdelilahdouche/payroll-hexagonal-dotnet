using SmartNova.Api.Requests;
using SmartNova.Application.Requests;
using SmartNova.Application.UseCases;

namespace SmartNova.Api.Endpoints;

/// <summary>The payslip routes, including the e-mailing of a validated payslip.</summary>
public static class PayslipEndpoints
{
    public static IEndpointRouteBuilder MapPayslipEndpoints(this IEndpointRouteBuilder api)
    {
        api.MapPost(
            "/payslips",
            async (CreatePayslipRequest request, ICreatePayslipUseCase service, CancellationToken ct) =>
            {
                var payslip = await service.ExecuteAsync(request, ct);
                return Results.Created($"/api/payslips/{payslip.Id}", payslip);
            }
        );

        api.MapPost(
            "/payslips/{id:guid}/status",
            async (
                Guid id,
                ChangePayslipStatusHttpRequest body,
                IChangePayslipStatusUseCase service,
                CancellationToken ct
            ) => Results.Ok(await service.ExecuteAsync(new ChangePayslipStatusRequest(id, body.Action, body.Etag), ct))
        );

        api.MapPost(
            "/payslips/{id:guid}/send-email",
            async (Guid id, ISendPayslipByEmailUseCase service, CancellationToken ct) =>
                Results.Ok(await service.ExecuteAsync(new SendPayslipByEmailRequest(id), ct))
        );

        return api;
    }
}
