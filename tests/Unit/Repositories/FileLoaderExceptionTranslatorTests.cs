using CloudFin.VendorService.Api.Exceptions;
using CloudFin.VendorService.Api.Repositories;
using FileLoader;

namespace CloudFin.VendorService.UnitTests.Repositories;

public sealed class FileLoaderExceptionTranslatorTests
{
    [Fact]
    public void Translate_maps_not_found_status()
    {
        var translated = FileLoaderExceptionTranslator.Translate(
            new ApiException("Supplier not found", FileLoaderStatusCodes.NotFound));

        Assert.IsType<VendorNotFoundException>(translated);
    }

    [Fact]
    public void Translate_maps_conflict_status()
    {
        var translated = FileLoaderExceptionTranslator.Translate(
            new ApiException("Supplier already exists", FileLoaderStatusCodes.Conflict));

        Assert.IsType<VendorConflictException>(translated);
    }

    [Fact]
    public void Translate_maps_unknown_status_to_data_source_error()
    {
        var translated = FileLoaderExceptionTranslator.Translate(
            new ApiException("Unknown", 999));

        Assert.IsType<VendorDataSourceException>(translated);
    }
}
