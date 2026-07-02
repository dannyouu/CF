using CloudFin.VendorService.Api.Configuration;
using CloudFin.VendorService.Api.Repositories;
using FileLoader;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SqlServerLoader;

namespace CloudFin.VendorService.UnitTests.Configuration;

public sealed class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddConfiguredVendorData_registers_only_file_loader()
    {
        var services = new ServiceCollection();
        services.AddLogging();

        services.AddConfiguredVendorData(CreateConfiguration(
            VendorLoaderType.File));

        using var provider = services.BuildServiceProvider();

        Assert.IsType<FileVendorRepository>(
            provider.GetRequiredService<IVendorRepository>());
        Assert.NotNull(provider.GetService<Loader>());
        Assert.Null(provider.GetService<DataLoader>());
    }

    [Fact]
    public void AddConfiguredVendorData_registers_only_sql_loader()
    {
        var services = new ServiceCollection();
        services.AddLogging();

        services.AddConfiguredVendorData(CreateConfiguration(
            VendorLoaderType.SqlServer));

        using var provider = services.BuildServiceProvider();

        Assert.IsType<SqlServerVendorRepository>(
            provider.GetRequiredService<IVendorRepository>());
        Assert.NotNull(provider.GetService<DataLoader>());
        Assert.Null(provider.GetService<Loader>());
    }

    [Fact]
    public void AddConfiguredVendorData_rejects_unknown_loader()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["VendorData:ActiveLoader"] = "Unknown"
            })
            .Build();

        var services = new ServiceCollection();

        Assert.Throws<InvalidOperationException>(
            () => services.AddConfiguredVendorData(configuration));
    }

    private static IConfiguration CreateConfiguration(
        VendorLoaderType loaderType)
    {
        var settings = new Dictionary<string, string?>
        {
            ["VendorData:ActiveLoader"] = loaderType.ToString()
        };

        if (loaderType == VendorLoaderType.File)
        {
            settings["VendorData:File:FilePath"] = "suppliers.txt";
        }
        else
        {
            settings["VendorData:SqlServer:Server"] = "server";
            settings["VendorData:SqlServer:UserId"] = "userid";
            settings["VendorData:SqlServer:Password"] = "password";
        }

        return new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();
    }
}
