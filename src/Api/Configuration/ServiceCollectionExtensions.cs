using CloudFin.VendorService.Api.Repositories;
using FileLoader;
using Microsoft.Extensions.Options;
using SqlServerLoader;

namespace CloudFin.VendorService.Api.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddConfiguredVendorData(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetRequiredSection(
            VendorDataOptions.SectionName);

        services
            .AddOptions<VendorDataOptions>()
            .Bind(section)
            .ValidateOnStart();

        services.AddSingleton<
            IValidateOptions<VendorDataOptions>,
            VendorDataOptionsValidator>();

        var activeLoader = ParseActiveLoader(section);

        switch (activeLoader)
        {
            case VendorLoaderType.File:
                RegisterFileLoader(services);
                break;

            case VendorLoaderType.SqlServer:
                RegisterSqlServerLoader(services);
                break;

            default:
                throw new InvalidOperationException(
                    $"Unsupported vendor loader '{activeLoader}'.");
        }

        return services;
    }

    private static VendorLoaderType ParseActiveLoader(
        IConfigurationSection section)
    {
        var configuredValue = section[nameof(VendorDataOptions.ActiveLoader)];

        if (!Enum.TryParse<VendorLoaderType>(
                configuredValue,
                ignoreCase: true,
                out var activeLoader) ||
            !Enum.IsDefined(typeof(VendorLoaderType), activeLoader))
        {
            throw new InvalidOperationException(
                "VendorData:ActiveLoader must be 'File' or 'SqlServer'.");
        }

        return activeLoader;
    }

    private static void RegisterFileLoader(IServiceCollection services)
    {
        services.AddSingleton(serviceProvider =>
        {
            var options = serviceProvider
                .GetRequiredService<IOptions<VendorDataOptions>>()
                .Value;

            return new Loader(options.File.FilePath);
        });

        services.AddSingleton<IVendorRepository, FileVendorRepository>();
    }

    private static void RegisterSqlServerLoader(IServiceCollection services)
    {
        services.AddSingleton(serviceProvider =>
        {
            var options = serviceProvider
                .GetRequiredService<IOptions<VendorDataOptions>>()
                .Value;

            return new DataLoader(
                options.SqlServer.Server,
                options.SqlServer.UserId,
                options.SqlServer.Password);
        });

        services.AddSingleton<IVendorRepository, SqlServerVendorRepository>();
    }
}
