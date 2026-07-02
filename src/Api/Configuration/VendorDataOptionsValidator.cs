using Microsoft.Extensions.Options;

namespace CloudFin.VendorService.Api.Configuration;

public sealed class VendorDataOptionsValidator : IValidateOptions<VendorDataOptions>
{
    public ValidateOptionsResult Validate(
        string? name,
        VendorDataOptions options)
    {
        if (!Enum.IsDefined(typeof(VendorLoaderType), options.ActiveLoader))
        {
            return ValidateOptionsResult.Fail(
                "VendorData:ActiveLoader is not supported.");
        }

        return options.ActiveLoader switch
        {
            VendorLoaderType.File => ValidateFile(options.File),
            VendorLoaderType.SqlServer => ValidateSqlServer(options.SqlServer),
            _ => ValidateOptionsResult.Fail(
                "VendorData:ActiveLoader is not supported.")
        };
    }

    private static ValidateOptionsResult ValidateFile(
        FileLoaderOptions options)
    {
        return string.IsNullOrWhiteSpace(options.FilePath)
            ? ValidateOptionsResult.Fail(
                "VendorData:File:FilePath is required when the File loader is active.")
            : ValidateOptionsResult.Success;
    }

    private static ValidateOptionsResult ValidateSqlServer(
        SqlServerLoaderOptions options)
    {
        var missingSettings = new List<string>();

        if (string.IsNullOrWhiteSpace(options.Server))
        {
            missingSettings.Add("Server");
        }

        if (string.IsNullOrWhiteSpace(options.UserId))
        {
            missingSettings.Add("UserId");
        }

        if (string.IsNullOrWhiteSpace(options.Password))
        {
            missingSettings.Add("Password");
        }

        return missingSettings.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(
                $"The following VendorData:SqlServer settings are required: " +
                string.Join(", ", missingSettings));
    }
}
