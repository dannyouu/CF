using CloudFin.VendorService.Api.Exceptions;
using CloudFin.VendorService.Api.Repositories;

namespace CloudFin.VendorService.UnitTests.Repositories;

public sealed class SqlServerLoaderExceptionTranslatorTests
{
    [Fact]
    public void Translate_maps_not_found_message()
    {
        var translated = SqlServerLoaderExceptionTranslator.Translate(
            new Exception(SqlServerLoaderMessages.NotFound));

        Assert.IsType<VendorNotFoundException>(translated);
    }

    [Fact]
    public void Translate_maps_conflict_message()
    {
        var translated = SqlServerLoaderExceptionTranslator.Translate(
            new Exception(SqlServerLoaderMessages.Conflict));

        Assert.IsType<VendorConflictException>(translated);
    }

    [Fact]
    public void Translate_maps_connection_error_to_data_source_error()
    {
        var translated = SqlServerLoaderExceptionTranslator.Translate(
            new ArgumentException("Wrong connection info"));

        Assert.IsType<VendorDataSourceException>(translated);
    }
}
