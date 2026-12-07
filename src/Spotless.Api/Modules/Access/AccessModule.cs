namespace Spotless.Api.Modules.Access;

public static class AccessModule
{
    /// <summary>Rejestracja serwisów modułu szlabanu.</summary>
    public static IServiceCollection AddAccessModule(this IServiceCollection services)
    {
        services.AddScoped<AccessPermissionService>();
        return services;
    }
}
