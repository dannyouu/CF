namespace CloudFin.VendorService.Api.Configuration;

public enum VendorLoaderType
{
    File,
    SqlServer
}

public sealed class VendorDataOptions
{
    public const string SectionName = "VendorData";

    public VendorLoaderType ActiveLoader { get; init; } = VendorLoaderType.File;

    public FileLoaderOptions File { get; init; } = new();

    public SqlServerLoaderOptions SqlServer { get; init; } = new();
}

public sealed class FileLoaderOptions
{
    public string FilePath { get; init; } = string.Empty;
}

public sealed class SqlServerLoaderOptions
{
    public string Server { get; init; } = string.Empty;

    public string UserId { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;
}
