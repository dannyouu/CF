using CloudFin.VendorService.Api.Exceptions;

namespace CloudFin.VendorService.Api.Repositories;

internal static class SqlServerLoaderMessages
{
    internal const string NotFound = "Trader not found";
    internal const string Validation = "Code and description are required";
    internal const string Conflict = "Trader already exists";
}

internal static class SqlServerLoaderExceptionTranslator
{
    internal static VendorApiException Translate(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        if (exception is ArgumentException)
        {
            return new VendorDataSourceException(
                "The SQL vendor data source is unavailable.",
                exception);
        }

        return exception.Message switch
        {
            SqlServerLoaderMessages.NotFound =>
                new VendorNotFoundException(innerException: exception),

            SqlServerLoaderMessages.Validation =>
                new VendorValidationException(
                    "Id and name are required.",
                    exception),

            SqlServerLoaderMessages.Conflict =>
                new VendorConflictException(innerException: exception),

            _ => new VendorDataSourceException(
                "The SQL vendor loader failed.",
                exception)
        };
    }
}
