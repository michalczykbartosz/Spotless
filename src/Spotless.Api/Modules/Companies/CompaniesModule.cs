namespace Spotless.Api.Modules.Companies;

public static class CompaniesModule
{
    public static IServiceCollection AddCompaniesModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<CompanyOptions>(
            configuration.GetSection(CompanyOptions.SectionName));

        services.AddScoped<OffHoursRuleService>();

        return services;
    }
}
