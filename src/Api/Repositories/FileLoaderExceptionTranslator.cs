using CloudFin.VendorService.Api.Exceptions;
using FileLoader;

namespace CloudFin.VendorService.Api.Repositories;

internal static class FileLoaderStatusCodes
{
    internal const int NotFound = 1;
    internal const int Validation = 2;
    internal const int Conflict = 3;
    internal const int DataSourceFailure = 5;
}

internal static class FileLoaderExceptionTranslator
{
    internal static VendorApiException Translate(ApiException exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        return exception.StatusCode switch
        {
            FileLoaderStatusCodes.NotFound =>
                new VendorNotFoundException(innerException: exception),

            FileLoaderStatusCodes.Validation =>
                new VendorValidationException(
                    "Id and name are required.",
                    exception),

            FileLoaderStatusCodes.Conflict =>
                new VendorConflictException(innerException: exception),

            FileLoaderStatusCodes.DataSourceFailure =>
                new VendorDataSourceException(
                    "The file vendor data source is unavailable.",
                    exception),

            _ => new VendorDataSourceException(
                "The file vendor loader failed.",
                exception)
        };
    }
}
