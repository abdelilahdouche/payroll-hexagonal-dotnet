using SmartNova.Api.Endpoints;
using SmartNova.Api.Extensions;
using SmartNova.Api.Middleware;
using SmartNova.Application;
using SmartNova.Infrastructure;

// Composition root only: it wires the pieces together and holds no logic of its own.
var builder = WebApplication.CreateBuilder(args);
builder.Environment.EnsureDatabaseIsConfigured(builder.Configuration);

builder.Services.AddProblemDetails();
builder.Services.AddApplicationServices();
builder.Services.AddSmartNovaInfrastructure(builder.Configuration);
builder.Services.UseCompanyScopePerRequest();
builder.Services.AddExceptionTranslators();

var app = builder.Build();
await app.Services.InitializeSmartNovaDatabaseAsync();

app.UseHttpsRedirection();
app.UseMiddleware<ExceptionTranslationMiddleware>();
app.UseMiddleware<CompanyScopeMiddleware>();

var api = app.MapGroup("/api");
api.MapEmployeeEndpoints();
api.MapPayslipEndpoints();

app.Run();

// Lets the integration tests start the real API in memory (WebApplicationFactory<Program>)
public partial class Program;
