using Microsoft.Extensions.DependencyInjection.Extensions;
using Spotless.Api.Modules.Support;

namespace Spotless.Api.Modules.Owners;

/// <summary>
/// Moduł Osoby 2 (Adrian): prywatny właściciel i jego miejsca.
/// Rejestracja w Program.cs: builder.Services.AddOwnersModule(builder.Configuration);
/// </summary>
public static class OwnersModule
{
    public static IServiceCollection AddOwnersModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<OwnersOptions>(configuration.GetSection(OwnersOptions.SectionName));

        // CurrentUser pochodzi z modułu Support; TryAdd – żeby nie zależeć od kolejności rejestracji modułów.
        services.AddHttpContextAccessor();
        services.TryAddScoped<CurrentUser>();

        services.AddScoped<OwnerSpotService>();
        return services;
    }
}

/// <summary>Błąd biznesowy modułu Owners z kodem HTTP.</summary>
public sealed class OwnersException(int status, string message) : Exception(message)
{
    public int Status { get; } = status;
}
