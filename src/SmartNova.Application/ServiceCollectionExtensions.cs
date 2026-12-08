namespace SmartNova.Application;

public static class ServiceCollectionExtensions
{
    /// <summary>Registers every use case behind its own interface: endpoints and tests inject <c>ICreatePayslipUseCase</c>, never <c>CreatePayslipUseCase</c>.</summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        return services
            .AddScoped<ISaveEmployeeUseCase, SaveEmployeeUseCase>()
            .AddScoped<IGetEmployeeUseCase, GetEmployeeUseCase>()
            .AddScoped<IListEmployeesUseCase, ListEmployeesUseCase>()
            .AddScoped<ICreatePayslipUseCase, CreatePayslipUseCase>()
            .AddScoped<IChangePayslipStatusUseCase, ChangePayslipStatusUseCase>()
            .AddScoped<ISendPayslipByEmailUseCase, SendPayslipByEmailUseCase>()
            .AddSingleton<IPayslipEmailComposer, PayslipEmailComposer>();
    }
}
