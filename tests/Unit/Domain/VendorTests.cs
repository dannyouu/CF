using CloudFin.VendorService.Api.Domain;
using CloudFin.VendorService.Api.Exceptions;

namespace CloudFin.VendorService.UnitTests.Domain;

public sealed class VendorTests
{
    [Fact]
    public void Create_normalizes_values()
    {
        var vendor = Vendor.Create(
            "  vendor-1  ",
            "  Vendor One  ",
            "  Sofia  ");

        Assert.Equal("vendor-1", vendor.Id);
        Assert.Equal("Vendor One", vendor.Name);
        Assert.Equal("Sofia", vendor.Address);
    }

    [Fact]
    public void Create_converts_blank_address_to_null()
    {
        var vendor = Vendor.Create("vendor-1", "Vendor One", "   ");

        Assert.Null(vendor.Address);
    }

    [Theory]
    [InlineData("", "Vendor")]
    [InlineData("   ", "Vendor")]
    [InlineData("vendor-1", "")]
    [InlineData("vendor-1", "   ")]
    public void Create_rejects_missing_required_values(
        string id,
        string name)
    {
        Assert.Throws<VendorValidationException>(
            () => Vendor.Create(id, name, null));
    }

    [Fact]
    public void Create_rejects_values_over_the_domain_limits()
    {
        var id = new string('x', Vendor.MaxIdLength + 1);

        Assert.Throws<VendorValidationException>(
            () => Vendor.Create(id, "Vendor", null));
    }
}
