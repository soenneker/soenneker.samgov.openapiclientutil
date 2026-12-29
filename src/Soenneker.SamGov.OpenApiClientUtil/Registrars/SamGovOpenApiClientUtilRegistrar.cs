using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.SamGov.HttpClients.Registrars;
using Soenneker.SamGov.OpenApiClientUtil.Abstract;

namespace Soenneker.SamGov.OpenApiClientUtil.Registrars;

/// <summary>
/// Registers the OpenAPI client utility for dependency injection.
/// </summary>
public static class SamGovOpenApiClientUtilRegistrar
{
    /// <summary>
    /// Adds <see cref="SamGovOpenApiClientUtil"/> as a singleton service. <para/>
    /// </summary>
    public static IServiceCollection AddSamGovOpenApiClientUtilAsSingleton(this IServiceCollection services)
    {
        services.AddSamGovOpenApiHttpClientAsSingleton()
                .TryAddSingleton<ISamGovOpenApiClientUtil, SamGovOpenApiClientUtil>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="SamGovOpenApiClientUtil"/> as a scoped service. <para/>
    /// </summary>
    public static IServiceCollection AddSamGovOpenApiClientUtilAsScoped(this IServiceCollection services)
    {
        services.AddSamGovOpenApiHttpClientAsSingleton()
                .TryAddScoped<ISamGovOpenApiClientUtil, SamGovOpenApiClientUtil>();

        return services;
    }
}
