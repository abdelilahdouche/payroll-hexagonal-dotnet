using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using SmartNova.Infrastructure.Email;
using SmartNova.Infrastructure.Security;

namespace SmartNova.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSmartNovaInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var connectionString = configuration.GetConnectionString("SmartNova");

        // SQL Server when a connection string is given, the EF in-memory provider otherwise (tests, trying the API)
        services.AddDbContext<SmartNovaDbContext>(options =>
        {
            if (!string.IsNullOrWhiteSpace(connectionString))
                options.UseSqlServer(connectionString);
            else
                options.UseInMemoryDatabase(configuration["InMemoryDatabase"] ?? "SmartNova");
        });

        services.TryAddSingleton(TimeProvider.System);

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IPayslipRepository, PayslipRepository>();
        services.AddScoped<IPayslipNumberGenerator, PayslipNumberGenerator>();

        services.AddSingleton<DefaultCompanyScopeProvider>();
        services.AddSingleton<ICompanyScopeProvider>(sp => sp.GetRequiredService<DefaultCompanyScopeProvider>());
        services.AddSingleton<ICompanyScopeSelector>(sp => sp.GetRequiredService<DefaultCompanyScopeProvider>());

        // E-mail: the port is implemented by Mailjet through a typed HttpClient (its pool and its timeout are the factory's)
        services.Configure<MailjetOptions>(configuration.GetSection(MailjetOptions.Section));
        services.AddSingleton<IMailjetRequestFactory, MailjetRequestFactory>();
        services.AddSingleton<IMailjetResponseParser, MailjetResponseParser>();
        services
            .AddHttpClient<IEmailSender, MailjetEmailSender>(
                (sp, client) =>
                {
                    var options = sp.GetRequiredService<IOptions<MailjetOptions>>().Value;
                    client.BaseAddress = new Uri(
                        options.BaseUrl.EndsWith('/') ? options.BaseUrl : options.BaseUrl + "/"
                    );
                    // The limits belong to the resilience pipeline below, not to the HttpClient
                    client.Timeout = Timeout.InfiniteTimeSpan;
                }
            )
            .AddResilienceHandler("mailjet", (pipeline, context) =>
                MailjetResiliencePipeline.Configure(
                    pipeline,
                    context.ServiceProvider.GetRequiredService<IOptions<MailjetOptions>>().Value
                )
            );

        return services;
    }
}
