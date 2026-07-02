using System.ComponentModel.DataAnnotations;
using CloudFin.VendorService.Api.Domain;

namespace CloudFin.VendorService.Api.Contracts;

public sealed class CreateVendorRequest
{
    [Required]
    [StringLength(Vendor.MaxIdLength)]
    public string Id { get; init; } = string.Empty;

    [Required]
    [StringLength(Vendor.MaxNameLength)]
    public string Name { get; init; } = string.Empty;

    [StringLength(Vendor.MaxAddressLength)]
    public string? Address { get; init; }
}
