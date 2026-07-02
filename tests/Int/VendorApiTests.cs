using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CloudFin.VendorService.Api.Configuration;
using CloudFin.VendorService.Api.Contracts;

namespace CloudFin.VendorService.IntegrationTests;

public sealed class VendorApiTests
{
    [Theory]
    [InlineData(VendorLoaderType.File)]
    [InlineData(VendorLoaderType.SqlServer)]
    public async Task Invalid_request_returns_validation_problem_details(
        VendorLoaderType loaderType)
    {
        using var factory = new VendorApiFactory(loaderType);
        using var client = factory.CreateHttpsClient();

        using var response = await client.PostAsJsonAsync(
            "/api/vendors",
            new { id = "", name = "", address = "Sofia" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertProblemCodeAsync(response, "validation_failed");
    }

    [Theory]
    [InlineData(VendorLoaderType.File)]
    [InlineData(VendorLoaderType.SqlServer)]
    public async Task Data_source_failure_returns_service_unavailable(
        VendorLoaderType loaderType)
    {
        using var factory = new VendorApiFactory(
            loaderType,
            validDataSource: false);
        using var client = factory.CreateHttpsClient();

        using var response = await client.GetAsync("/api/vendors");

        Assert.Equal(
            HttpStatusCode.ServiceUnavailable,
            response.StatusCode);
        await AssertProblemCodeAsync(response, "vendor_data_source_error");
    }

    private static async Task AssertProblemCodeAsync(
        HttpResponseMessage response,
        string expectedCode)
    {
        var json = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);

        Assert.Equal(
            expectedCode,
            document.RootElement.GetProperty("code").GetString());
        Assert.True(document.RootElement.TryGetProperty("traceId", out _));
    }
}
