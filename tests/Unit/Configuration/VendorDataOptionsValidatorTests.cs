using CloudFin.VendorService.Api.Configuration;

namespace CloudFin.VendorService.UnitTests.Configuration;

public sealed class VendorDataOptionsValidatorTests
{
    private readonly VendorDataOptionsValidator _validator = new();

    [Fact]
    public void Validate_accepts_file_configuration_without_sql_credentials()
    {
        var options = new VendorDataOptions
        {
            ActiveLoader = VendorLoaderType.File,
            File = new FileLoaderOptions { FilePath = "suppliers.txt" },
            SqlServer = new SqlServerLoaderOptions()
        };

        var result = _validator.Validate(null, options);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_accepts_sql_configuration_without_file_path()
    {
        var options = new VendorDataOptions
        {
            ActiveLoader = VendorLoaderType.SqlServer,
            File = new FileLoaderOptions(),
            SqlServer = new SqlServerLoaderOptions
            {
                Server = "server",
                UserId = "userid",
                Password = "password"
            }
        };

        var result = _validator.Validate(null, options);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_rejects_missing_selected_loader_configuration()
    {
        var options = new VendorDataOptions
        {
            ActiveLoader = VendorLoaderType.SqlServer
        };

        var result = _validator.Validate(null, options);

        Assert.True(result.Failed);
        var failureMessage = result.FailureMessage ?? string.Empty;
        Assert.Contains("Server", failureMessage);
        Assert.Contains("UserId", failureMessage);
        Assert.Contains("Password", failureMessage);
    }
}
