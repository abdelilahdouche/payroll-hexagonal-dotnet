# Copilot instructions

This repository is a .NET 10 sample of a hexagonal (ports and adapters) architecture around a Moroccan payroll domain:
employees, payslips, and sending a payslip by e-mail through the Mailjet API. Follow the practices below when you suggest or write code.
Domain vocabulary and code are in English.

## Solution layout

```
src/
  SmartNova.Domain          entities, value objects, enums, DomainException (no dependency)
  SmartNova.Application     use cases, requests, responses, ports, mappers (depends on Domain only)
  SmartNova.Infrastructure  adapters: EF Core, Mailjet, clock, company scope (depends on Application and Domain)
  SmartNova.Api             composition root, middlewares, error translators, endpoints (minimal API)
tests/
  SmartNova.Tests.Domain          unit tests of the domain
  SmartNova.Tests.Application     unit tests of the use cases, hand-written fakes
  SmartNova.Tests.Infrastructure  integration tests: EF Core (in memory and real SQL Server), Mailjet adapter
  SmartNova.Tests.Api             integration tests: the real API started in memory
  SmartNova.Tests.Architecture    rules on layers, naming and one type per file
  SmartNova.Tests.Support         shared test data and fakes (no tests)
```

## Dependency rule

- Dependencies only point towards the domain. Domain references nothing; Application references Domain only;
  Infrastructure never references Api. `SmartNova.Tests.Architecture` fails the build when this is broken.
- Ports (interfaces the use cases need: repositories, `IEmailSender`, `IPayslipNumberGenerator`...) are declared in **Application**
  and implemented in **Infrastructure**. A use case never references EF Core, `HttpClient` or Mailjet.
- Keep ports narrow (interface segregation): only the methods a use case really calls. Do not add `Delete` without a delete use case.

## One type per file

- One top-level type per file, nested types included. The file is named after the type
  (`MailjetSendRequest` in `MailjetSendRequest.cs`). Records of a contract, fakes and test helpers follow the same rule.
- `SmartNova.Tests.Architecture` scans the sources and fails otherwise.

## Use cases, requests and responses

- One use case = one interface + one implementation: `ICreatePayslipUseCase` / `CreatePayslipUseCase`, with a single method
  `Task<TResponse> ExecuteAsync(TRequest request, CancellationToken cancellationToken = default)`.
- Input types end with `Request`, output types with `Response`. They live in `Application/Requests` and `Application/Responses`.
- **Requests and responses never expose a domain entity or value object** (no `Contract`, `SalaryRevision`, `Employee` in a public contract).
  Use dedicated types (`ContractRequest`, `ContractResponse`) and map in `Application/Mapping` with extension methods
  (`ToDomain()`, `ToResponse()`). Domain enums may be shared: they are a closed vocabulary.
- Register every use case behind its interface (`services.AddScoped<ICreatePayslipUseCase, CreatePayslipUseCase>()`).
  Endpoints and tests inject the interface, never the class.
- Use cases carry the business rules of the flow (existence, company ownership, optimistic concurrency check, status rules).
  They call domain behaviour; they do not reimplement it.

## Domain

- Rich entities: private setters, behaviour methods, invariants enforced by throwing `DomainException`.
  Prefer small intention-revealing methods (`Rename`, `ChangeEmail`, `AddSalaryRevision`) over one method with many nullable parameters.
- History is dated and append-only: a raise is a new `SalaryRevision`, never an overwrite. Query it with `SalaryOn(date)`.
- **The domain does not read the clock.** No `DateTime.UtcNow`, `DateTime.Now` or `DateTimeOffset.UtcNow` in `SmartNova.Domain`.
  A business date (validation) is passed by the caller (`payslip.Apply(action, now, userId)`).
- Audit columns (`CreatedAt`, `UpdatedAt`, `CreatedBy`, `UpdatedBy`) are stamped by the persistence adapter, not by the domain.
- Entities restored from the database go through a static `Restore(...)` factory, which replays no rule.

## Time

- Inject `TimeProvider`. Register `TimeProvider.System` with `TryAddSingleton` so a test can replace it.
- Tests use a `FixedTimeProvider` that they advance by hand. No test depends on the real clock.

## Persistence (EF Core)

- EF does **not** map domain entities. A separate persistence model (`*Entity` in `Infrastructure/Models`) is configured in
  `EntityConfigurations` (one `IEntityTypeConfiguration<T>` per entity) and converted by mappers in `Infrastructure/Mapping`.
- Repositories read untracked (`AsNoTracking`) and save a fresh copy. Child rows are synchronised with `ChildSync`
  (update the ones that stay, add the new ones, remove the others).
- Optimistic concurrency with a `rowversion` (`Etag`). Replace the original value with the version the caller loaded before saving.
- Multi-tenancy: a global query filter applies the company id to every query. Do not rely on a `Where(CompanyId == ...)` written by hand.
- Unique indexes protect invariants that a check cannot (employee number per company, one payslip per employee/period/fortnight,
  payslip number per company). A violation is translated to HTTP 409 by the API.
- `JSON` columns for what is read as a block, columns for totals, a table for lines.
- Payslip numbering lives in `IPayslipNumberGenerator`, not in the repository.

## E-mail and Mailjet

- The use case depends on two ports: `IPayslipEmailComposer` (the wording) and `IEmailSender` (the delivery).
- `MailjetEmailSender` only orchestrates. The request format is `MailjetRequestFactory`, the reading of the answer is
  `MailjetResponseParser`, each behind an interface. Mailjet JSON contracts are `internal`, one record per file.
- Nothing leaks past the port: callers get an `EmailSendResult` or an `EmailDeliveryException`, never a Mailjet type.
- Use a typed `HttpClient` registered with `AddHttpClient`. Keys come from the environment or user secrets
  (`Mailjet__ApiKey`, `Mailjet__SecretKey`, `Mailjet__SenderEmail`), never from a file in the repository.
- Never log or put in an exception message the recipient address, the subject or the body of an e-mail.
- Resilience is a pipeline on the `HttpClient` (`MailjetResiliencePipeline`, Polly): total timeout, retry with exponential backoff and jitter,
  circuit breaker, timeout per attempt. Retry only what proves that nothing was sent (connection failure, 429, 502, 503, 504).
  Do not retry a 4xx, a 500 or a timeout: the message may already have left and the e-mail would be sent twice.

## API

- `Program.cs` is composition only: it wires extension methods, middlewares and endpoint groups. No business logic.
- One responsibility per middleware (`CompanyScopeMiddleware`, `ExceptionTranslationMiddleware`).
- Errors are translated by `IExceptionTranslator` implementations (`DomainException` -> 400, concurrency or unique index -> 409,
  e-mail provider failure -> 502). Adding a kind of failure means adding a translator, not editing the middleware.
  An unknown exception stays a 500: do not hide a bug behind a polite answer.
- Endpoints are grouped in classes (`EmployeeEndpoints`, `PayslipEndpoints`), call a use case through its interface and shape the HTTP answer.
- The company scope is `Scoped` in a server (a request must never see the company of another).
- Outside development the API refuses to start without a connection string.
- Authentication is out of scope of this sample: `X-Company-Id` is trusted. State it, never present it as secure.

## Logging

- Use `ILogger<T>`. Log a failure with its exception and structured parameters (`{StatusCode}`), never with interpolated strings.
- Do not log personal data or the content of an e-mail. Log a 5xx with its exception and a refusal with its HTTP status.

## C# style

- Nullable reference types enabled. Primary constructors for dependency injection. Collection expressions (`[]`) and target-typed `new`.
- Pass a `CancellationToken` through every asynchronous call; use `ConfigureAwait(false)` in library code (Infrastructure).
- Prefer composition over inheritance, small classes with a single reason to change, and intention-revealing names.
- Comments explain **why** a choice was made, not what the line does. XML documentation only where it adds information.
- Code is formatted by CSharpier (`dotnet csharpier format src tests`), 120 columns, 4 spaces, LF, UTF-8 (`.editorconfig`).
  Do not hand-format against it.

## Testing

- xUnit. No mocking framework: write small fakes by hand (`FakeEmployeeRepository`, `FakeEmailSender`, `StubHttpMessageHandler`).
- Test names say the behaviour: `A_validated_payslip_is_sent_to_the_employee_through_the_port`. Arrange / act / assert, one idea per test.
- Domain tests: invariants, history, transitions. Application tests: the rules of a use case with fake ports.
- Infrastructure tests go through the real dependency injection (`NovaHost`) on the EF in-memory provider, with one database and one
  company id per test so that tests never see each other's data. Mailjet is tested with a stubbed `HttpMessageHandler`:
  no network and no account. Resilience is tested through the real registration with a handler that fails on purpose.
- The in-memory provider has no `rowversion`, no unique index and compares strings with case sensitivity. What depends on them
  is tested against a real SQL Server with Testcontainers (`[DockerFact]`: skipped with a reason when Docker is not running).
- API tests start the real application with `WebApplicationFactory<Program>` (environment `Testing`) and replace the e-mail sender.
- A new port, use case, request or response must respect the architecture tests; run the whole solution before pushing:

```powershell
dotnet test SmartNova.TechTest.slnx
```

## Security and configuration

- Secrets (API keys) come from environment variables or user secrets. Never commit a key, even a test key that looks real.
- Validate input in the domain, not in the endpoint. Return the reason of a refusal, never a stack trace.
- Treat every dependency vulnerability warning (NU1902, NU1903) as an error to fix: pin the patched version.
