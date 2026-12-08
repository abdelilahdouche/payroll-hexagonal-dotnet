using SmartNova.Api.ErrorHandling;

namespace SmartNova.Api.Extensions;

public static class ExceptionTranslatorExtensions
{
    /// <summary>Registers the translators in the order they are asked: the concurrency one before the general database one, which it is a kind of.</summary>
    public static IServiceCollection AddExceptionTranslators(this IServiceCollection services)
    {
        services.AddSingleton<IExceptionTranslator, DomainExceptionTranslator>();
        services.AddSingleton<IExceptionTranslator, ConcurrencyExceptionTranslator>();
        services.AddSingleton<IExceptionTranslator, UniqueConstraintExceptionTranslator>();
        services.AddSingleton<IExceptionTranslator, EmailDeliveryExceptionTranslator>();
        return services;
    }
}
