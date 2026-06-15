using Microsoft.Extensions.DependencyInjection;
using UnitConversion.Application.Interfaces;
using UnitConversion.Application.Services;
using UnitConversion.Infrastructure.Converters;
using UnitConversion.Infrastructure.Repositories;

namespace UnitConversion.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        services.AddSingleton<IUnitDefinitionRepository,
            InMemoryUnitDefinitionRepository>();

        services.AddScoped<IConversionService,
            ConversionService>();

        services.AddScoped<IUnitConverter,
            LengthConverter>();

        services.AddScoped<IUnitConverter,
            WeightConverter>();

        services.AddScoped<IUnitConverter,
            TemperatureConverter>();

        return services;
    }
}