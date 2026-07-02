using CloudFin.VendorService.Api.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace CloudFin.VendorService.IntegrationTests;

internal sealed class VendorApiFactory : WebApplicationFactory<Program>
{
    private readonly VendorLoaderType _activeLoader;
    private readonly bool _validDataSource;

    internal VendorApiFactory(
        VendorLoaderType activeLoader,
        bool validDataSource = true)
    {
        _activeLoader = activeLoader;
        _validDataSource = validDataSource;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(CreateSettings());
        });
    }

    internal HttpClient CreateHttpsClient()
    {
        return CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
    }

    private Dictionary<string, string?> CreateSettings()
    {
        var settings = new Dictionary<string, string?>
        {
            ["VendorData:ActiveLoader"] = _activeLoader.ToString(),
            ["VendorData:File:FilePath"] = string.Empty,
            ["VendorData:SqlServer:Server"] = string.Empty,
            ["VendorData:SqlServer:UserId"] = string.Empty,
            ["VendorData:SqlServer:Password"] = string.Empty
        };

        if (_activeLoader == VendorLoaderType.File)
        {
            settings["VendorData:File:FilePath"] =
                _validDataSource ? "suppliers.txt" : "missing.txt";
        }
        else
        {
            settings["VendorData:SqlServer:Server"] =
                _validDataSource ? "server" : "wrong";
            settings["VendorData:SqlServer:UserId"] =
                _validDataSource ? "userid" : "wrong";
            settings["VendorData:SqlServer:Password"] =
                _validDataSource ? "password" : "wrong";
        }

        return settings;
    }
}
