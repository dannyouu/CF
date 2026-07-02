namespace CloudFin.VendorService.Api.Exceptions;

public abstract class VendorApiException : Exception
{
    protected VendorApiException(
        string message,
        int statusCode,
        string errorCode,
        Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
    }

    public int StatusCode { get; }

    public string ErrorCode { get; }
}

public sealed class VendorNotFoundException : VendorApiException
{
    public VendorNotFoundException(
        string message = "Vendor not found.",
        Exception? innerException = null)
        : base(
            message,
            StatusCodes.Status404NotFound,
            "vendor_not_found",
            innerException)
    {
    }
}

public sealed class VendorValidationException : VendorApiException
{
    public VendorValidationException(
        string message,
        Exception? innerException = null)
        : base(
            message,
            StatusCodes.Status400BadRequest,
            "vendor_validation_failed",
            innerException)
    {
    }
}

public sealed class VendorConflictException : VendorApiException
{
    public VendorConflictException(
        string message = "A vendor with this id already exists.",
        Exception? innerException = null)
        : base(
            message,
            StatusCodes.Status409Conflict,
            "vendor_already_exists",
            innerException)
    {
    }
}

public sealed class VendorDataSourceException : VendorApiException
{
    public VendorDataSourceException(
        string message,
        Exception? innerException = null)
        : base(
            message,
            StatusCodes.Status503ServiceUnavailable,
            "vendor_data_source_error",
            innerException)
    {
    }
}
