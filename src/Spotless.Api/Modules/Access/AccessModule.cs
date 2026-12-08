namespace Spotless.Api.Modules.Access;

public static class AccessModule
{
    /// <summary>Rejestracja serwisów modułu szlabanu.</summary>
    public static IServiceCollection AddAccessModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<AccessOptions>()
            .Bind(configuration.GetSection(AccessOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<EntryEventAppendOnlyInterceptor>();
        services.AddScoped<AccessPermissionService>();
        services.AddHostedService<EntryEventRetentionService>();
        return services;
    }
}
